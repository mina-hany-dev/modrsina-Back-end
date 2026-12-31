using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IPasswordResetService
    {
        Task<TemporaryPasswordDto> IssueTemporaryPasswordAsync(Guid teacherPublicId);
        Task ConfirmAsync(ConfirmPasswordResetDto dto);
    }
}
