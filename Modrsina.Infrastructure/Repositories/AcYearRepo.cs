using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class AcYearRepo : IAcYearRepo
    {
        private readonly ModrsinadbContext _context;

        public AcYearRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistsAsync(int acYearId, Level level)
        {
            return await _context.AcYear
                .AnyAsync(x => x.Id == acYearId && x.Level == level);
        }

        public async Task<List<AcYear>> GetAllAsync()
        {
            return await _context.AcYear
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<AcYear?> GetByIdAsync(int id)
        {
            return await _context.AcYear
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> HasStudentsAsync(int acYearId)
        {
            return await _context.students
                .AnyAsync(x => x.AcYearId == acYearId);
        }

        public async Task AddAsync(AcYear acYear)
        {
            await _context.AcYear.AddAsync(acYear);
        }

        public void Update(AcYear acYear)
        {
            _context.AcYear.Update(acYear);
        }

        public void Delete(AcYear acYear)
        {
            _context.AcYear.Remove(acYear);
        }
    }
}
