using Modrsina.Domain.Entities;

namespace Modrsina.Application.Interface
{
    public interface ITeacherCodeService
    {
        string CreateCodeForTeacher(string Name);
        Task<string> AddCodeAsync(Teacher teacher);
        Task<string> EnsureCodeAsync(Teacher teacher);
        Task<string> CreateUniqueCodeAsync(Teacher teacher);
    }
}
