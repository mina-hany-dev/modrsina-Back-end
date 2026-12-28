using Modrsina.Domain.Entities;

namespace Modrsina.Domain.Interfaces
{
    public interface ITeacherCode
    {
        Task<string> GetCode(int TeacherId);
        Task<string> AddCodeAsync(TeacherCode teacherCode);
        Task<bool> IsCodeExistsAsync(string code);
        Task<TeacherCode?> GetTeacherCode(string Code);
        Task<TeacherCode?> GetByTeacherIdAsync(int teacherId);
        Task UpdateAsync(TeacherCode teacherCode);
    }
}
