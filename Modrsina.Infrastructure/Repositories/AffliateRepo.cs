using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Infrastructure.Repositories
{
    public class AffliateRepo : IAffliate
    {
        private readonly ModrsinadbContext _context;

        public AffliateRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Affiliate affiliate)
        {
            await _context.affiliates.AddAsync(affiliate);
        }

        public async Task UpdateAsync(Affiliate affiliate)
        {
            _context.affiliates.Update(affiliate);
        }

        public async Task DeleteAsync(int Id)
        {
            var affiliate = await _context.affiliates
                .FindAsync(Id);

            if (affiliate == null)
                throw new KeyNotFoundException("Affiliate not found.");

            _context.affiliates.Remove(affiliate);
        }

        public async Task<Affiliate?> GetByIdAsync(int UserId)
        {
            var affiliate = await _context.affiliates
                .FirstOrDefaultAsync(a => a.UserId == UserId);
            return affiliate ?? null;
        }
        public async Task<Affiliate?> GetByCodeAsync(string code)
        {
            var affiliate = await _context.affiliates
                .FirstOrDefaultAsync(a => a.Code == code);
            return affiliate ?? null;
        }
    }
}
