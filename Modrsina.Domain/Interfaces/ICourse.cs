using Modrsina.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface ICourse
    {
        Task<int> AddCourseAsync(Course course);

        Task DeleteCourseAsync(Course course);

        Task<List<Course>> GetCoursesWithTeacherId(int teacherId);

        Task<Course?> GetCourseByIdAsync(int courseId);
        Task UpdateCourseAsync(Course course);
        Task<Course?> GetCourseByPublicIdAsync(Guid coursePublicId);
    }
}
