using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;

namespace Modrsina.Domain.Interfaces
{
    public interface IAcYearRepo
    {
        Task<bool> ExistsAsync(int acYearId, Level level);
        Task<List<AcYear>> GetAllAsync();
        Task<AcYear?> GetByIdAsync(int id);
        Task<bool> HasStudentsAsync(int acYearId);
        Task AddAsync(AcYear acYear);
        void Update(AcYear acYear);
        void Delete(AcYear acYear);
    }
}
