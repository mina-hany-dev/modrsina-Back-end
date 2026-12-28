using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class CourseService(IUserRepo userRepo,IJwtTokenService jwtTokenService,ICourse course , IUnitOfWork unitOfWork, ITeacherLevel teacherLevel) : ICourseService
    {
        private readonly ICourse _courseRepo = course;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IJwtTokenService _jwtService = jwtTokenService;
        private readonly IUserRepo _userrepo = userRepo;
        private readonly ITeacherLevel _teacherLevel = teacherLevel;

        public async Task<int?> AddCourseAsync(AddCourseDto dto)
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

            return course.Id;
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
