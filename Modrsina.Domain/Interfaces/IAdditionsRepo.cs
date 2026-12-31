using Modrsina.Domain.Entities;

namespace Modrsina.Domain.Interfaces
{
    public interface IAdditionsRepo
    {
        Task<Additions?> GetByIdAsync(int id);

        Task<List<Additions>> GetAllAsync();

        Task AddAsync(Additions addition);

        Task UpdateAsync(Additions addition);

        Task DeleteAsync(Additions addition);
    }
}
