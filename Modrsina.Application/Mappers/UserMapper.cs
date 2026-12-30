using Modrsina.Application.DTOs;
using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Mappers
{
    public static class UserMapper
    {
        public static UserDto ToDto(UserBase user)
        {
            return new UserDto
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                Country = user.Country,
                LastActivity = user.LastActivity ?? DateTime.UtcNow,
                PublicId = user.PublicId,
                Role = user.Role
            };
        }

        public static TeacherDto ToTeacherDto(Teacher teacher)
        {
            return new TeacherDto
            {
                FirstName = teacher.FirstName,
                LastName = teacher.LastName,
                PhoneNumber = teacher.PhoneNumber,
                Email = teacher.Email,
                Country = teacher.Country,
                LastActivity = teacher.LastActivity ?? DateTime.UtcNow,
                PublicId = teacher.PublicId,
                Role = teacher.Role,

                Img = teacher.Img,
                IsStop = teacher.IsStop,
                Wallet = teacher.Wallet,
                
            };
        }

        public static StudentDto ToStudentDto(Student student)
        {
            return new StudentDto
            {
                FirstName = student.FirstName,
                LastName = student.LastName,
                PhoneNumber = student.PhoneNumber,
                Email = student.Email,
                Country = student.Country,
                LastActivity = student.LastActivity ?? DateTime.UtcNow,
                PublicId = student.PublicId,
                Role = student.Role,

                Level = student.Level,
                AcYearId = student.AcYearId,
                ParentPhoneNumber = student.ParentPhoneNumber
            };
        }
    }
}

