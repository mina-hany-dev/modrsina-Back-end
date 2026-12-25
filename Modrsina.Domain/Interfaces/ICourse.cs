using Modrsina.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface ICourse
    {
        Task<int> AddCourseAsync(Course course);

        Task DeleteCourseAsync(int courseId);

        Task<List<Course>> GetCoursesWithTeacherId(int teacherId);

        Task<Course?> GetCourseByIdAsync(int courseId);
        Task UpdateCourseAsync(Course course);
        Task<int?> GetCourseIdByPublicIdAsync(Guid coursePublicId);
    }
}
