using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IPlanRequestService
    {
        Task<PlanRequestDto> CreateAsync(CreatePlanRequestDto dto);
        Task<List<PlanRequestDto>> GetPendingAsync();
        Task<PlanRequestDto> ApproveAsync(int requestId);
    }
}
