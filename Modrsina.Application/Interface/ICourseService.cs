using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface ICourseService
    {
        Task<int?> AddCourseAsync(AddCourseDto dto);
        Task<List<CourseDto>?> GetCoursesDetailsWithTeacherId(int TeacherId);
        Task<List<CourseDto>> GetMyCoursesAsync();
    }
}
