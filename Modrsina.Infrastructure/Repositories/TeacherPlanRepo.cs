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
    public class TeacherPlanRepo : ITeacherPlan
    {
        private readonly ModrsinadbContext _context;

        public TeacherPlanRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TeacherPlan plan)
        {
            await _context.TeacherPlans.AddAsync(plan);
        }

        public async Task Remove(int Id)
        {
            var plan = await _context.TeacherPlans.FindAsync(Id);

            if (plan is null)
                return;

            _context.TeacherPlans.Remove(plan);
        }

        public async Task update(TeacherPlan plan)
        {
            _context.TeacherPlans.Update(plan);
        }
        public async Task<TeacherPlan?> GetTeacherPlanIdByTeacherId(int TeacherId)
        {
            var now = DateTime.UtcNow;

            return await _context.TeacherPlans
                .Where(x =>
                    x.TeacherId == TeacherId &&
                    !x.IsStop &&
                    x.StartIn <= now &&
                    x.ExpaireAt > now)
                .OrderByDescending(x => x.ExpaireAt)
                .FirstOrDefaultAsync();
        }
    }
}
