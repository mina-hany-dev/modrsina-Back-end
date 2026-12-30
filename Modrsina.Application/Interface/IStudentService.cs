using Modrsina.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Interface
{
    public interface IStudentService
    {
        Task<JoinStudentResultDto> JoinStudent(string code);
        Task<List<StudentTeacherDto>> GetMyTeachersAsync();
        Task ChangeMyPasswordAsync(ChangePasswordDto dto);
        Task UpdateMyProfileAsync(UpdateStudentProfileDto dto);
        Task DeleteMyAccountAsync(DeleteAccountDto dto);
        Task RemoveMyTeacherAsync(Guid teacherPublicId, RemoveTeacherDto dto);
    }
}
