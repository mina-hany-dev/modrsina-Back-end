using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface ITeacherPlanService
    {
        Task<TeacherPlandto?> GetTeacherPlan();
    }
}
