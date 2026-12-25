using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface IRequestsRepo
    {
        Task AddAsync(Requests request);

        Task<Requests?> GetByIdAsync(int id);

        Task<List<Requests>> GetByUserIdAsync(int userId);

        Task<List<Requests>> GetPendingRequestsAsync();

        Task SaveChangesAsync();
    }
}
