using Modrsina.Domain.Entities;

namespace Modrsina.Domain.Interfaces
{
    public interface ITeacherPlan
    {
        Task AddAsync(TeacherPlan plan);
        Task Remove(int Id);
        Task update(TeacherPlan plan);
        Task<TeacherPlan?> GetTeacherPlanIdByTeacherId(int TeacherId);
    }
}
