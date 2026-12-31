using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class AdditionsRepo : IAdditionsRepo
    {
        private readonly ModrsinadbContext _context;

        public AdditionsRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task<Additions?> GetByIdAsync(int id)
        {
            return await _context.Additions
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Additions addition)
        {
            await _context.Additions.AddAsync(addition);
        }

        public async Task<List<Additions>> GetAllAsync()
        {
            return await _context.Additions
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .ToListAsync();
        }
    
        public Task UpdateAsync(Additions addition)
        {
            _context.Additions.Update(addition);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Additions addition)
        {
            _context.Additions.Remove(addition);
            return Task.CompletedTask;
        }
}
}
