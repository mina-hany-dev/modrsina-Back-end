using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IPasswordResetService
    {
        Task ConfirmAsync(ConfirmPasswordResetDto dto);
    }
}
