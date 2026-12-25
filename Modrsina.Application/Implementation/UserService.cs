using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Implementation
{
    public class UserService(IUserRepo userRepo,IJwtTokenService jwtTokenService) : IUserService
    {
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        public async Task<UserDto> GetUserData(int? Id = null)
        {
            int userId = Id ?? _jwtTokenService.GetIdByJwt();


            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null)
                throw new KeyNotFoundException("User not found.");

            return user switch
            {
                Teacher teacher => UserMapper.ToTeacherDto(teacher),
                Student student => UserMapper.ToStudentDto(student),
                _ => UserMapper.ToDto(user)
            };
        }
    }
}
