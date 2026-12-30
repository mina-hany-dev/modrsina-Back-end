using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface ITeacherStudent
    {
        Task AddAsync(TeacherStudent teacherStudent);

        Task<TeacherStudent?> GetByIdAsync(int id);

        Task<TeacherStudent?> GetByTeacherAndStudentAsync(
            int teacherId,
            int studentId);

        Task<List<TeacherStudent>> GetByTeacherIdAsync(int teacherId);

        Task<List<TeacherStudent>> GetByStudentIdAsync(int studentId);

        Task<bool> ExistsAsync(int teacherId, int studentId);

        Task DeleteAsync(TeacherStudent teacherStudent);
        Task<List<Teacher>> GetTeachersByStudentIdAsync(int studentId);

        Task<List<TeacherStudent>> GetWithStudentsByTeacherIdAsync(int teacherId);
        Task RemoveStudentDataAsync(int teacherId, int studentId);
    }
}
