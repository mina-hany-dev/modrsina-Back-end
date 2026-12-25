using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class AffiliateUserRepo : IUserAffiliate
    {
        private readonly ModrsinadbContext _context;

        public AffiliateUserRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UserAffiliate userAffiliate)
        {
            await _context.Set<UserAffiliate>().AddAsync(userAffiliate);
        }

        public async Task<UserAffiliate?> GetByNewTeacherIdAsync(int teacherId)
        {
            return await _context.Set<UserAffiliate>()
                .FirstOrDefaultAsync(x => x.NewTeacherId == teacherId);
        }

        public async Task<List<UserAffiliate>> GetByOldUserIdAsync(int userId)
        {
            return await _context.Set<UserAffiliate>()
                .Where(x => x.OldUserId == userId)
                .ToListAsync();
        }

        public async Task<bool> ExistsByNewTeacherIdAsync(int teacherId)
        {
            return await _context.Set<UserAffiliate>()
                .AnyAsync(x => x.NewTeacherId == teacherId);
        }
    }
}