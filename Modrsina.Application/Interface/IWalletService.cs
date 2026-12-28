using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IWalletService
    {
        Task<TeacherPlandto> BuyPlanAsync(int planId);
        Task<TeacherAdditionDto> BuyAdditionAsync(int additionId);
        Task<List<AdditionDto>> GetAdditionsAsync();
    }
}
