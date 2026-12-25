using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface IAffliate
    {
        Task AddAsync(Affiliate affiliate);
        Task UpdateAsync(Affiliate affiliate);
        Task DeleteAsync(int Id);
        Task<Affiliate?> GetByIdAsync(int UserId);
        Task<Affiliate?> GetByCodeAsync(string code);
    }
}
