using Modrsina.Domain.Entities;

namespace Modrsina.Domain.Interfaces
{
    public interface ICourseEnrollmentRepo
    {
        Task AddAsync(CourseEnrollment enrollment);

        Task<CourseEnrollment?> GetAsync(int courseId, int studentId);

        Task<bool> ExistsAsync(int courseId, int studentId);

        Task<List<CourseEnrollment>> GetByStudentIdAsync(int studentId);

        Task<List<CourseEnrollment>> GetByCourseIdAsync(int courseId);
    }
}
