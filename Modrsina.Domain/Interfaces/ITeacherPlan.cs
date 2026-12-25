using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface ITeacherPlan
    {
        Task AddAsync(TeacherPlan plan);
        Task Remove(int Id);
        Task update(TeacherPlan plan);
        Task<TeacherPlan> GetTeacherPlanIdByTeacherId(int TeacherId);
    }
}
