using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface IPlan
    {
        Task AddAsync(Plans plan);
        Task Remove(int Id);
        Task update(Plans plan);
        Task<Plans?> GetPlan(int Id, bool GetDefaltPlan = false);
        Task<bool> CheckIfPlanisDefaltPlan(int PlanId);
        Task<List<Plans>> GetAllAsync();
    }
}
