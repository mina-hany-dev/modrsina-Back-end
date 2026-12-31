using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface ITeacherService
    {
        Task<List<TeacherStudentDto>> GetMyStudentsAsync();
        Task<TeacherCodeDto> RotateMyJoinCodeAsync();
        Task<TeacherCodeDto> SetMyJoinCodeActiveAsync(bool isActive);
        Task<TeacherProfileDto> GetMyProfileAsync();
        Task<TeacherProfileDto> UpdateMyProfileAsync(UpdateTeacherProfileDto dto);
        Task ChangeMyPasswordAsync(ChangePasswordDto dto);
        Task<TeacherProfileDto> SetMyAvatarAsync(IImageFile file);
        Task<List<TeacherLevelDto>> GetMyLevelsAsync();
        Task<TeacherLevelDto> AddMyLevelAsync(AddTeacherLevelDto dto);
        Task RemoveMyLevelAsync(Domain.enums.Level level);
    }
}
