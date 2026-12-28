using Modrsina.Application.DTOs;
using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Interface
{
    public interface IAccountService
    {
        Task<bool> RegisterStudentAsync(RegisterStudentDto registerStudentDto);
        Task<bool> RegisterTeacherAsync(RegisterTeacherDto registerTeacherDto);
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<bool> FirstLogin(FirstLoginDto dto);
        Task<LoginResponseDto> RefreshAsync(string? refreshToken);
        Task LogoutAsync(string? refreshToken);
    }
}
