using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class CourseService(
        IUserRepo userRepo,
        IJwtTokenService jwtTokenService,
        ICourse course,
        IUnitOfWork unitOfWork,
        ITeacherLevel teacherLevel,
        IExam exam,
        ICourseEnrollmentRepo enrollmentRepo,
        IVedioRepo vedioRepo,
        IFileStorageService fileStorageService) : ICourseService
    {
        private readonly ICourse _courseRepo = course;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IJwtTokenService _jwtService = jwtTokenService;
        private readonly IUserRepo _userrepo = userRepo;
        private readonly ITeacherLevel _teacherLevel = teacherLevel;
        private readonly IExam _exam = exam;
        private readonly ICourseEnrollmentRepo _enrollmentRepo = enrollmentRepo;
        private readonly IVedioRepo _vedioRepo = vedioRepo;
        private readonly IFileStorageService _fileStorageService = fileStorageService;

        public async Task<CourseDto> AddCourseAsync(AddCourseDto dto)
        {
            if (dto == null)
                throw new BadRequestException("Error in Dto");

            var userId =  _jwtService.GetIdByJwt();
            var User = await _userrepo.GetByIdAsync(userId);

            if (User == null)
            {
                throw new NotFoundException("User Not Found");
            }
            if(User.Role != Roles.Teacher)
            {
                throw new ForbiddenException("Not Accessable");
            }

            var teacherLevel = await ResolveTeacherLevelAsync(userId, dto.Level);

            var course = Course.Create(
                dto.Title,
                dto.Description,
                userId,
                dto.price,
                teacherLevel.Level
            );

            await _courseRepo.AddCourseAsync(course);

            teacherLevel.IncreaseCountOfCourses();

            await _unitOfWork.SaveChangesAsync();

            return CourseMapper.ToDto(course);
        }

        public async Task<CourseDto> UpdateAsync(UpdateCourseDto dto)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await GetOwnedCourseAsync(dto.PublicId, teacherId);

            course.UpdateDetails(dto.Title, dto.Description);
            course.ChangePrice(dto.price);
            course.updateLastUpdate();

            await _courseRepo.UpdateCourseAsync(course);
            await _unitOfWork.SaveChangesAsync();

            return CourseMapper.ToDto(course);
        }

        public async Task DeleteAsync(Guid publicId)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await GetOwnedCourseAsync(publicId, teacherId);

            var exams = await _exam.GetByCourseIdAsync(course.Id);

            if (exams.Any())
                throw new BadRequestException(
                    "This course has exams. Close the course instead of deleting it.");

            if (course.Level.HasValue)
            {
                var level = await _teacherLevel
                    .GetByTeacherIdAndLevelAsync(teacherId, course.Level.Value);

                level?.DecreaseCountOfCourses();
            }

            await _courseRepo.DeleteCourseAsync(course);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<CourseDto>?> GetCoursesDetailsWithTeacherId(int TeacherId)
        {
            var Courses = await _courseRepo.GetCoursesWithTeacherId(TeacherId);
            return CourseMapper.ToDtoList(Courses);
        }

        public async Task<List<CourseDto>> GetMyCoursesAsync()
        {
            var userId = _jwtService.GetIdByJwt();

            var user = await _userrepo.GetByIdAsync(userId);

            if (user is not Teacher)
                throw new ForbiddenException("Not Accessable");

            var courses = await _courseRepo.GetCoursesWithTeacherId(userId);

            return CourseMapper.ToDtoList(courses);
        }

        public async Task<List<CourseDto>> GetEnrolledCoursesAsync()
        {
            var studentId = _jwtService.GetIdByJwt();

            var user = await _userrepo.GetByIdAsync(studentId);

            if (user is not Student)
                throw new ForbiddenException("Student account required.");

            var enrollments = await _enrollmentRepo.GetByStudentIdAsync(studentId);

            var courses = new List<CourseDto>();

            foreach (var enrollment in enrollments)
            {
                var course = await _courseRepo.GetCourseByIdAsync(enrollment.CourseId);

                if (course is null)
                    continue;

                courses.Add(CourseMapper.ToDto(course));
            }

            return courses;
        }

        public async Task<CourseDetailsDto> GetCourseDetailsAsync(Guid publicId)
        {
            var userId = _jwtService.GetIdByJwt();

            var user = await _userrepo.GetByIdAsync(userId);

            if (user is null)
                throw new NotFoundException("User Not Found");

            var course = await _courseRepo.GetCourseByPublicIdAsync(publicId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            var isOwner = user.Role == Roles.Admin ||
                (user is Teacher && course.TeacherId == userId);

            if (!isOwner)
            {
                if (user is not Student)
                    throw new ForbiddenException("Not Accessable");

                var isEnrolled = await _enrollmentRepo
                    .ExistsAsync(course.Id, userId);

                if (!isEnrolled)
                    throw new ForbiddenException(
                        "You are not enrolled in this course.");
            }

            var videos = await _vedioRepo.GetByCourseIdAsync(course.Id);

            var exams = await _exam.GetByCourseIdAsync(course.Id);

            return new CourseDetailsDto
            {
                Id = course.Id,
                PublicId = course.PublicId,
                Title = course.Title,
                Description = course.Description,
                CreatedAt = course.CreatedAt,
                LastUpdatedAt = course.LastUpdatedAt,
                IsBlocked = course.IsBlocked,
                Closed = course.Closed,
                ImgPath = course.ImgPath,
                price = course.Price,
                Level = course.Level,
                Videos = VideoMapper.ToManagementDtoList(
                    videos.Where(x => isOwner || x.IsActive)),
                Exams = exams
                    .Where(x => isOwner || x.IsActive)
                    .Select(ExamMapper.ToDto)
                    .ToList()
            };
        }

        public async Task<CourseDetailsDto> SetClosedAsync(Guid publicId, bool closed)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await GetOwnedCourseAsync(publicId, teacherId);

            course.SetClosed(closed);

            await _courseRepo.UpdateCourseAsync(course);
            await _unitOfWork.SaveChangesAsync();

            return await GetCourseDetailsAsync(publicId);
        }

        public async Task<CourseDetailsDto> SetBlockedAsync(Guid publicId, bool blocked)
        {
            var userId = _jwtService.GetIdByJwt();

            var user = await _userrepo.GetByIdAsync(userId);

            if (user is null || user.Role != Roles.Admin)
                throw new ForbiddenException("Admin account required.");

            var course = await _courseRepo.GetCourseByPublicIdAsync(publicId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            course.SetBlocked(blocked);

            await _courseRepo.UpdateCourseAsync(course);
            await _unitOfWork.SaveChangesAsync();

            return await GetCourseDetailsAsync(publicId);
        }

        public async Task<CourseDetailsDto> SetImageAsync(Guid publicId, IImageFile file)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await GetOwnedCourseAsync(publicId, teacherId);

            if (file is null || file.Length == 0)
                throw new BadRequestException("Please select an image.");

            if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                throw new BadRequestException("The course image must be an image.");

            var path = await _fileStorageService.SaveAsync(file, "courses");

            course.ChangeImage(path);

            await _courseRepo.UpdateCourseAsync(course);
            await _unitOfWork.SaveChangesAsync();

            return await GetCourseDetailsAsync(publicId);
        }

        public async Task<CourseStudentsDto> GetStudentsAsync(Guid publicId)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await GetOwnedCourseAsync(publicId, teacherId);

            var enrollments = await _enrollmentRepo.GetByCourseIdAsync(course.Id);

            var videos = await _vedioRepo.GetByCourseIdAsync(course.Id);

            var exams = await _exam.GetByCourseIdAsync(course.Id);

            return new CourseStudentsDto
            {
                PublicId = course.PublicId,
                Title = course.Title,
                CountOfStudents = enrollments.Count,
                CountOfVideos = videos.Count,
                CountOfExams = exams.Count(),
                Students = enrollments
                    .Where(x => x.Student is not null)
                    .Select(x => new CourseStudentDto
                    {
                        PublicId = x.Student.PublicId,
                        Name = $"{x.Student.FirstName} {x.Student.LastName}",
                        PhoneNumber = x.Student.PhoneNumber,
                        Level = x.Student.Level,
                        EnrolledAt = x.EnrolledAt
                    })
                    .ToList()
            };
        }

        private async Task<int> GetCurrentTeacherIdAsync()
        {
            var userId = _jwtService.GetIdByJwt();

            var user = await _userrepo.GetByIdAsync(userId);

            if (user is not Teacher)
                throw new ForbiddenException("Not Accessable");

            return userId;
        }

        private async Task<Course> GetOwnedCourseAsync(Guid publicId, int teacherId)
        {
            var course = await _courseRepo.GetCourseByPublicIdAsync(publicId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.TeacherId != teacherId)
                throw new ForbiddenException(
                    "You are not authorized to change this course.");

            return course;
        }

        private async Task<TeacherLevels> ResolveTeacherLevelAsync(
            int teacherId,
            Level? level)
        {
            var levels = await _teacherLevel.GetLevlesByTeacherId(teacherId);

            if (levels.Count == 0)
                throw new BadRequestException("Teacher has no levels.");

            if (level.HasValue)
            {
                var match = levels
                    .FirstOrDefault(x => x.Level == level.Value);

                if (match is null)
                    throw new ForbiddenException(
                        "Teacher does not teach this level.");

                return match;
            }

            if (levels.Count == 1)
                return levels[0];

            throw new BadRequestException(
                "Course level is required when the teacher teaches more than one level.");
        }
    }
}
