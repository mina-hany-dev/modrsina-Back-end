using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Interface
{
    public interface ITeacherCodeService
    {
        string CreateCodeForTeacher(string Name);
        Task<string> AddCodeAsync(Teacher teacher);
    }
}
