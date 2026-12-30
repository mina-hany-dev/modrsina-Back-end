using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IAcYearService
    {
        Task<List<AcYearDto>> GetAllAsync();
    }
}