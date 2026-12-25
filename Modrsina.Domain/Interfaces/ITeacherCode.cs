using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface ITeacherCode
    {
        Task<string> GetCode(int TeacherId);
        Task<string> AddCodeAsync(TeacherCode teacherCode);
        Task<bool> IsCodeExistsAsync(string code);
        Task<TeacherCode?> GetTeacherCode(string Code);
    }
}
