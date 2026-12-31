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
    public class PlanRepo: IPlan
    {
        private readonly ModrsinadbContext _context;

        public PlanRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Plans plan)
        {
            await _context.Plans.AddAsync(plan);
        }

        public async Task Remove(int Id)
        {
            var plan = await _context.Plans.FindAsync(Id);

            if (plan is null)
                return;

            _context.Plans.Remove(plan);
        }

        public async Task update(Plans plan)
        {
             _context.Plans.Update(plan);
        }
        public async Task<Plans?> GetPlan(int Id = 0, bool GetDefaltPlan = false)
        {
            if(!GetDefaltPlan && Id == 0) return null;

            if (GetDefaltPlan)
            {
                return await _context.Plans
                    .SingleOrDefaultAsync(x => x.defaultPlan);
            }

            return await _context.Plans
                .FirstOrDefaultAsync(x => x.Id == Id);
        }
        public async Task<List<Plans>> GetAllAsync()
        {
            return await _context.Plans
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        public async Task<bool> CheckIfPlanisDefaltPlan(int PlanId)
        {
            return await _context.Plans
                .AnyAsync(x => x.Id == PlanId && x.defaultPlan);
        }
    }
}
