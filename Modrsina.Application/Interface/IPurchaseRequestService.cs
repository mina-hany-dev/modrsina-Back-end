using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IPurchaseRequestService
    {
        Task<PurchaseRequestDto> CreatePlanRequestAsync(CreatePlanRequestDto dto);
        Task<PurchaseRequestDto> CreateAdditionRequestAsync(CreateAdditionRequestDto dto);
        Task<List<PurchaseRequestDto>> GetPendingAsync();
        Task<PurchaseRequestDto> ApproveAsync(int requestId);
        Task<PurchaseRequestDto> RejectAsync(int requestId);
    }
}
