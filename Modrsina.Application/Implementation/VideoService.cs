using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation
{
    public class VideoService(
        IBunnyStreamService bunnyStreamService,
        IUploadTokenService uploadTokenService,
        IVedioRepo vedioRepo,
        ICourse courseRepo,
        ICourseEnrollmentRepo enrollmentRepo,
        IUserRepo userRepo,
        IJwtTokenService jwtTokenService,
        IUnitOfWork unitOfWork) : IVideoService
    {
        private const int UploadExpireHours = 24;
        private const int CompleteGraceHours = 24;
        private const int BunnyStatusCreated = 0;
        private const int BunnyStatusError = 5;
        private const int BunnyStatusUploadFailed = 6;

        private readonly IBunnyStreamService _bunnyStreamService = bunnyStreamService;
        private readonly IUploadTokenService _uploadTokenService = uploadTokenService;
        private readonly IVedioRepo _vedioRepo = vedioRepo;
        private readonly ICourse _courseRepo = courseRepo;
        private readonly ICourseEnrollmentRepo _enrollmentRepo = enrollmentRepo;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<VideoUploadResultDto> UploadAsync(
            IImageFile file,
            int courseId,
            CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
                throw new BadRequestException("Please select a video.");

            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await _courseRepo.GetCourseByIdAsync(courseId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.TeacherId != teacherId)
                throw new ForbiddenException("You do not own this course.");

            string videoId;

            try
            {
                await using var stream = file.OpenReadStream();

                videoId = await _bunnyStreamService.UploadVideoAsync(
                    file.FileName,
                    stream,
                    cancellationToken);
            }
            catch (HttpRequestException)
            {
                throw new BadGatewayException("Bunny upload failed.");
            }

            var existing = await _vedioRepo.GetByCourseIdAsync(courseId);

            var order = existing.Count == 0
                ? 0
                : existing.Max(x => x.Order) + 1;

            var video = new Vedio(
                file.FileName,
                videoId,
                await ReadDurationAsync(videoId),
                order,
                courseId);

            await _vedioRepo.AddAsync(video);

            await _unitOfWork.SaveChangesAsync();

            return ToUploadResult(video);
        }

        public async Task<VideoUploadSessionDto> CreateUploadSessionAsync(
            CreateVideoUploadDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.FileName))
                throw new BadRequestException("Please select a video.");

            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await _courseRepo.GetCourseByIdAsync(dto.CourseId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.TeacherId != teacherId)
                throw new ForbiddenException("You do not own this course.");

            string videoId;

            try
            {
                videoId = await _bunnyStreamService.CreateVideoAsync(
                    dto.FileName,
                    cancellationToken);
            }
            catch (HttpRequestException)
            {
                throw new BadGatewayException("Bunny upload failed.");
            }

            var expireAt = DateTimeOffset.UtcNow.AddHours(UploadExpireHours);

            var credentials = _bunnyStreamService.CreateUploadCredentials(
                videoId,
                expireAt);

            var ticket = new UploadTicket
            {
                CourseId = dto.CourseId,
                TeacherId = teacherId,
                VideoId = videoId,
                Title = dto.FileName.Trim(),
                ExpiresAt = expireAt.AddHours(CompleteGraceHours)
            };

            return new VideoUploadSessionDto
            {
                UploadToken = _uploadTokenService.Create(ticket),
                TusEndpoint = credentials.TusEndpoint,
                VideoId = videoId,
                LibraryId = credentials.LibraryId,
                Signature = credentials.Signature,
                ExpireAt = credentials.ExpireAt.ToUnixTimeSeconds(),
                Title = ticket.Title
            };
        }

        public async Task<VideoUploadResultDto> CompleteUploadAsync(
            CompleteVideoUploadDto dto,
            CancellationToken cancellationToken = default)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.UploadToken))
                throw new BadRequestException("Invalid upload session.");

            var ticket = _uploadTokenService.Read(dto.UploadToken);

            if (ticket is null)
                throw new BadRequestException("Invalid upload session.");

            var teacherId = await GetCurrentTeacherIdAsync();

            if (ticket.TeacherId != teacherId)
                throw new ForbiddenException("You do not own this upload.");

            var course = await _courseRepo.GetCourseByIdAsync(ticket.CourseId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.TeacherId != teacherId)
                throw new ForbiddenException("You do not own this course.");

            var existing = await _vedioRepo.GetByCourseIdAsync(ticket.CourseId);

            var saved = existing.FirstOrDefault(x => x.VideoId == ticket.VideoId);

            if (saved is not null)
                return ToUploadResult(saved);

            int status;

            try
            {
                status = await _bunnyStreamService.GetVideoStatusAsync(
                    ticket.VideoId,
                    cancellationToken);
            }
            catch (HttpRequestException)
            {
                throw new BadGatewayException("Bunny upload failed.");
            }

            if (status is BunnyStatusCreated or BunnyStatusError or BunnyStatusUploadFailed)
                throw new BadRequestException("The video has not finished uploading.");

            var order = existing.Count == 0
                ? 0
                : existing.Max(x => x.Order) + 1;

            var video = new Vedio(
                ticket.Title,
                ticket.VideoId,
                await ReadDurationAsync(ticket.VideoId),
                order,
                ticket.CourseId,
                dto.Description);

            await _vedioRepo.AddAsync(video);

            await _unitOfWork.SaveChangesAsync();

            return ToUploadResult(video);
        }

        public async Task<int> SyncDurationAsync(Guid publicId)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var video = await _vedioRepo.GetByPublicIdAsync(publicId);

            if (video is null)
                throw new NotFoundException("Video not found.");

            var course = await _courseRepo.GetCourseByIdAsync(video.CourseId);

            if (course is null || course.TeacherId != teacherId)
                throw new ForbiddenException("You do not own this course.");

            var duration = await _bunnyStreamService
                .GetVideoDurationAsync(video.VideoId);

            if (duration <= 0)
                return video.DurationInSeconds;

            video.SetDuration(duration);

            await _unitOfWork.SaveChangesAsync();

            return video.DurationInSeconds;
        }

        public async Task<VideoWatchDto> GetForStudentAsync(Guid publicId)
        {
            var studentId = await GetCurrentStudentIdAsync();

            var video = await _vedioRepo.GetByPublicIdAsync(publicId);

            if (video is null)
                throw new NotFoundException("Video not found.");

            if (!video.IsActive)
                throw new BadRequestException("This video is not available.");

            var isEnrolled = await _enrollmentRepo
                .ExistsAsync(video.CourseId, studentId);

            if (!isEnrolled)
                throw new ForbiddenException(
                    "You are not enrolled in this course.");

            video.IncreaseViews();

            await _unitOfWork.SaveChangesAsync();

            return new VideoWatchDto
            {
                PublicId = video.PublicId,
                Title = video.Title,
                Description = video.Description,
                VideoId = video.VideoId,
                DurationInSeconds = video.DurationInSeconds,
                Views = video.Views
            };
        }

        public async Task<List<VideoManagementDto>> GetCourseVideosAsync(
            int courseId)
        {
            await GetOwnedCourseAsync(courseId);

            var videos = await _vedioRepo.GetByCourseIdAsync(courseId);

            return VideoMapper.ToManagementDtoList(videos);
        }

        public async Task<VideoManagementDto> UpdateAsync(UpdateVideoDto dto)
        {
            var video = await GetOwnedVideoAsync(dto.PublicId);

            try
            {
                video.UpdateDetails(dto.Title, dto.Description);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            await _vedioRepo.UpdateAsync(video);
            await _unitOfWork.SaveChangesAsync();

            return VideoMapper.ToManagementDto(video);
        }

        public async Task<List<VideoManagementDto>> ReorderAsync(
            ReorderVideosDto dto)
        {
            await GetOwnedCourseAsync(dto.CourseId);

            var videos = await _vedioRepo.GetByCourseIdAsync(dto.CourseId);

            if (dto.PublicIds.Count != videos.Count ||
                dto.PublicIds.Distinct().Count() != dto.PublicIds.Count)
            {
                throw new BadRequestException(
                    "Send every video of the course once, in the new order.");
            }

            var ordered = new List<Vedio>();

            for (var index = 0; index < dto.PublicIds.Count; index++)
            {
                var video = await _vedioRepo.GetByPublicIdAsync(dto.PublicIds[index]);

                if (video is null || video.CourseId != dto.CourseId)
                    throw new BadRequestException(
                        "A video does not belong to this course.");

                video.ChangeOrder(index);

                await _vedioRepo.UpdateAsync(video);

                ordered.Add(video);
            }

            await _unitOfWork.SaveChangesAsync();

            return VideoMapper.ToManagementDtoList(ordered);
        }

        public async Task<VideoManagementDto> SetActiveAsync(
            SetVideoActiveDto dto)
        {
            var video = await GetOwnedVideoAsync(dto.PublicId);

            if (dto.IsActive)
                video.Activate();
            else
                video.Deactivate();

            await _vedioRepo.UpdateAsync(video);
            await _unitOfWork.SaveChangesAsync();

            return VideoMapper.ToManagementDto(video);
        }

        public async Task DeleteAsync(Guid publicId)
        {
            var video = await GetOwnedVideoAsync(publicId);

            await _vedioRepo.DeleteAsync(video);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task<int> ReadDurationAsync(string videoId)
        {
            try
            {
                var duration = await _bunnyStreamService
                    .GetVideoDurationAsync(videoId);

                return duration > 0 ? duration : 0;
            }
            catch (HttpRequestException)
            {
                return 0;
            }
        }

        private async Task<Course> GetOwnedCourseAsync(int courseId)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await _courseRepo.GetCourseByIdAsync(courseId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.TeacherId != teacherId)
                throw new ForbiddenException("You do not own this course.");

            return course;
        }

        private async Task<Vedio> GetOwnedVideoAsync(Guid publicId)
        {
            var video = await _vedioRepo.GetByPublicIdAsync(publicId);

            if (video is null)
                throw new NotFoundException("Video not found.");

            await GetOwnedCourseAsync(video.CourseId);

            return video;
        }

        private static VideoUploadResultDto ToUploadResult(Vedio video)
        {
            return new VideoUploadResultDto
            {
                PublicId = video.PublicId,
                BunnyVideoId = video.VideoId,
                Message = "Video uploaded successfully."
            };
        }

        private async Task<int> GetCurrentStudentIdAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Student)
                throw new ForbiddenException("Student account required.");

            return userId;
        }

        private async Task<int> GetCurrentTeacherIdAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Teacher)
                throw new ForbiddenException("Teacher account required.");

            return userId;
        }
    }
}
