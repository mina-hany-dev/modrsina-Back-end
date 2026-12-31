using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface ICourseService
    {
        Task<CourseDto> AddCourseAsync(AddCourseDto dto);
        Task<List<CourseDto>?> GetCoursesDetailsWithTeacherId(int TeacherId);
        Task<List<CourseDto>> GetMyCoursesAsync();
        Task<CourseDto> UpdateAsync(UpdateCourseDto dto);
        Task DeleteAsync(Guid publicId);
        Task<List<CourseDto>> GetEnrolledCoursesAsync();
        Task<CourseDetailsDto> GetCourseDetailsAsync(Guid publicId);
        Task<CourseDetailsDto> SetClosedAsync(Guid publicId, bool closed);
        Task<CourseDetailsDto> SetBlockedAsync(Guid publicId, bool blocked);
        Task<CourseDetailsDto> SetImageAsync(Guid publicId, IImageFile file);
        Task<CourseStudentsDto> GetStudentsAsync(Guid publicId);
    }
}
