using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IPlanService
    {
        Task<List<PlanDto>> GetAllAsync();
        Task<PlanDto> CreateAsync(AddPlanDto dto);
        Task<PlanDto> UpdateAsync(UpdatePlanDto dto);
        Task DeleteAsync(int id);
    }
}
