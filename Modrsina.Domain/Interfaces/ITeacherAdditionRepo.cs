using Modrsina.Domain.Entities;

namespace Modrsina.Domain.Interfaces
{
    public interface ITeacherAdditionRepo
    {
        Task AddAsync(TeacherAddition teacherAddition);

        Task<List<TeacherAddition>> GetByPlanIdAsync(int teacherPlanId);
    }
}
