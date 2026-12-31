using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface ITeacherLevel
    {
        Task AddAsync(TeacherLevels teacherLevel);
        Task<List<TeacherLevels>> GetLevlesByTeacherId(int Id);
        Task<TeacherLevels?> GetByTeacherIdAndLevelAsync(int teacherId, Level level);
        Task DeleteAsync(TeacherLevels teacherLevel);
    }
}
