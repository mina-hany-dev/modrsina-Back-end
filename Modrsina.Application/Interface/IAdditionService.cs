using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IAdditionService
    {
        Task<AdditionDto> CreateAsync(AddAdditionDto dto);
    }
}
