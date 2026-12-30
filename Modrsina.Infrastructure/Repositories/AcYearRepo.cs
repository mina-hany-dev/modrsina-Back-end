using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class AcYearRepo(ModrsinadbContext context) : IAcYearRepo
    {
        private readonly ModrsinadbContext _context = context;

        public async Task<bool> ExistsAsync(int acYearId, Level level)
        {
            return await _context.Set<AcYear>()
                .AnyAsync(x => x.Id == acYearId && x.Level == level);
        }
        public async Task<List<AcYear>> GetAllAsync()
        {
            return await _context.Set<AcYear>()
                .AsNoTracking()
                .OrderBy(x => x.Level)
                .ThenBy(x => x.Id)
                .ToListAsync();
        }
    }
}