using Modrsina.Domain.enums;

namespace Modrsina.Domain.Interfaces
{
    public interface IAcYearRepo
    {
        Task<bool> ExistsAsync(int acYearId, Level level);
    }
}