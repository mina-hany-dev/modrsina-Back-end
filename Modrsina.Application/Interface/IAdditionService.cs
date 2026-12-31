using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IAdditionService
    {
        Task<List<AdditionDto>> GetAllAsync();
        Task<AdditionDto> CreateAsync(AddAdditionDto dto);
        Task<AdditionDto> UpdateAsync(UpdateAdditionDto dto);
        Task DeleteAsync(int id);
    }
}
