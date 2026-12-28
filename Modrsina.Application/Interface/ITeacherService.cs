using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface ITeacherService
    {
        Task<List<TeacherStudentDto>> GetMyStudentsAsync();
        Task<TeacherCodeDto> RotateMyJoinCodeAsync();
        Task<TeacherCodeDto> SetMyJoinCodeActiveAsync(bool isActive);
    }
}
