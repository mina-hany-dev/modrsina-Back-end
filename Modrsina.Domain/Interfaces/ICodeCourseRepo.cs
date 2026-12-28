using Modrsina.Domain.Entities;

namespace Modrsina.Domain.Interfaces
{
    public interface ICodeCourseRepo
    {
        Task AddAsync(CodeCourse codeCourse);

        Task<CodeCourse?> GetByCodeAsync(string code);

        Task<CodeCourse?> GetByIdAsync(int id);

        Task<List<CodeCourse>> GetByCourseIdAsync(int courseId);

        Task<bool> IsCodeExistsAsync(string code);

        Task UpdateAsync(CodeCourse codeCourse);
    }
}
