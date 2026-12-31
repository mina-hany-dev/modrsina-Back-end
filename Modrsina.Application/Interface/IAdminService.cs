using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IAdminService
    {
        Task<AdminDto> GetMeAsync();
        Task<AdminDto> CreateAsync(CreateAdminDto dto);
        Task<AdminDto> ChangeCredentialsAsync(ChangeAdminCredentialsDto dto);
    }
}
