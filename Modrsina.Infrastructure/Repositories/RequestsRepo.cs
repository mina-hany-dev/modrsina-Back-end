using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Infrastructure.Repositories
{
    public class RequestsRepo : IRequestsRepo
    {
        private readonly ModrsinadbContext _context;

        public RequestsRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Requests request)
        {
            await _context.Requests.AddAsync(request);
        }

        public async Task<Requests?> GetByIdAsync(int id)
        {
            return await _context.Requests
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Requests>> GetByUserIdAsync(int userId)
        {
            return await _context.Requests
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<Requests>> GetPendingRequestsAsync()
        {
            return await _context.Requests
                .Where(r => r.State == State.pending)
                .OrderBy(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
