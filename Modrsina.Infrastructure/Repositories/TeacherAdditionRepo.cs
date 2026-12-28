using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class TeacherAdditionRepo : ITeacherAdditionRepo
    {
        private readonly ModrsinadbContext _context;

        public TeacherAdditionRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TeacherAddition teacherAddition)
        {
            await _context.TeacherAdditions.AddAsync(teacherAddition);
        }

        public async Task<List<TeacherAddition>> GetByPlanIdAsync(int teacherPlanId)
        {
            return await _context.TeacherAdditions
                .AsNoTracking()
                .Where(x => x.TeacherPlanId == teacherPlanId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }
    }
}
