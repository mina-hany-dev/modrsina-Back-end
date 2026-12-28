using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation
{
    public class CodeCourseService(
        ICodeCourseRepo codeCourseRepo,
        ICourse courseRepo,
        ICourseEnrollmentRepo enrollmentRepo,
        IUserRepo userRepo,
        IJwtTokenService jwtTokenService,
        IUnitOfWork unitOfWork) : ICodeCourseService
    {
        private const int MaxCodesPerRequest = 100;

        private readonly ICodeCourseRepo _codeCourseRepo = codeCourseRepo;
        private readonly ICourse _courseRepo = courseRepo;
        private readonly ICourseEnrollmentRepo _enrollmentRepo = enrollmentRepo;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<CourseCodeDto>> CreateAsync(CreateCourseCodesDto dto)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            if (dto.Count <= 0 || dto.Count > MaxCodesPerRequest)
                throw new BadRequestException(
                    $"Count must be between 1 and {MaxCodesPerRequest}.");

            var course = await GetOwnedCourseAsync(dto.CoursePublicId, teacherId);

            var created = new List<CodeCourse>();

            for (var index = 0; index < dto.Count; index++)
            {
                string code;

                do
                {
                    code = TeacherCodeService.GenerateRandomCode(8);
                }
                while (await _codeCourseRepo.IsCodeExistsAsync(code) ||
                       created.Any(x => x.Code == code));

                var courseCode = CodeCourse.Create(code, course.Id);

                courseCode.Activate();

                await _codeCourseRepo.AddAsync(courseCode);

                created.Add(courseCode);
            }

            await _unitOfWork.SaveChangesAsync();

            return created.Select(ToDto).ToList();
        }

        public async Task<List<CourseCodeDto>> GetByCourseAsync(Guid coursePublicId)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await GetOwnedCourseAsync(coursePublicId, teacherId);

            var codes = await _codeCourseRepo.GetByCourseIdAsync(course.Id);

            return codes.Select(ToDto).ToList();
        }

        public async Task<CourseCodeDto> DeactivateAsync(int id)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var courseCode = await _codeCourseRepo.GetByIdAsync(id);

            if (courseCode is null)
                throw new NotFoundException("Code not found.");

            var course = await _courseRepo.GetCourseByIdAsync(courseCode.CourseId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.TeacherId != teacherId)
                throw new ForbiddenException(
                    "You are not authorized to change this code.");

            if (courseCode.Used)
                throw new BadRequestException("A used code cannot be deactivated.");

            courseCode.Deactivate();

            await _codeCourseRepo.UpdateAsync(courseCode);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(courseCode);
        }

        public async Task<CourseCodeDto> RedeemAsync(string code)
        {
            var studentId = await GetCurrentStudentIdAsync();

            var courseCode = await _codeCourseRepo.GetByCodeAsync(code);

            if (courseCode is null)
                throw new NotFoundException("Invalid code.");

            var course = await _courseRepo.GetCourseByIdAsync(courseCode.CourseId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.IsBlocked)
                throw new BadRequestException("This course is blocked.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                try
                {
                    courseCode.Redeem(studentId);
                }
                catch (InvalidOperationException ex)
                {
                    throw new BadRequestException(ex.Message);
                }

                var alreadyEnrolled = await _enrollmentRepo
                    .ExistsAsync(course.Id, studentId);

                if (!alreadyEnrolled)
                {
                    await _enrollmentRepo.AddAsync(
                        CourseEnrollment.Create(course.Id, studentId));
                }

                await _codeCourseRepo.UpdateAsync(courseCode);
                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return ToDto(courseCode);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        private async Task<int> GetCurrentTeacherIdAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Teacher)
                throw new ForbiddenException("Teacher account required.");

            return userId;
        }

        private async Task<int> GetCurrentStudentIdAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Student)
                throw new ForbiddenException("Student account required.");

            return userId;
        }

        private async Task<Course> GetOwnedCourseAsync(Guid publicId, int teacherId)
        {
            var courseId = await _courseRepo.GetCourseIdByPublicIdAsync(publicId);

            if (courseId is null)
                throw new NotFoundException("Course not found.");

            var course = await _courseRepo.GetCourseByIdAsync(courseId.Value);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.TeacherId != teacherId)
                throw new ForbiddenException(
                    "You are not authorized to change this course.");

            return course;
        }

        private static CourseCodeDto ToDto(CodeCourse courseCode)
        {
            return new CourseCodeDto
            {
                Id = courseCode.Id,
                Code = courseCode.Code,
                IsActive = courseCode.IsActive,
                Used = courseCode.Used,
                UsedAt = courseCode.UsedAt
            };
        }
    }
}
