using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation
{
    public class VideoService(
        IBunnyStreamService bunnyStreamService,
        IVedioRepo vedioRepo,
        ICourseEnrollmentRepo enrollmentRepo,
        IUserRepo userRepo,
        IJwtTokenService jwtTokenService,
        IUnitOfWork unitOfWork) : IVideoService
    {
        private readonly IBunnyStreamService _bunnyStreamService = bunnyStreamService;
        private readonly IVedioRepo _vedioRepo = vedioRepo;
        private readonly ICourseEnrollmentRepo _enrollmentRepo = enrollmentRepo;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<VideoUploadResultDto> UploadAsync(
            IImageFile file,
            CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
                throw new BadRequestException("Please select a video.");

            try
            {
                await using var stream = file.OpenReadStream();

                var videoId = await _bunnyStreamService.UploadVideoAsync(
                    file.FileName,
                    stream,
                    cancellationToken);

                return new VideoUploadResultDto
                {
                    BunnyVideoId = videoId,
                    Message = "Video uploaded successfully."
                };
            }
            catch (HttpRequestException)
            {
                throw new BadGatewayException("Bunny upload failed.");
            }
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

        private async Task<int> GetCurrentStudentIdAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Student)
                throw new ForbiddenException("Student account required.");

            return userId;
        }
    }
}
