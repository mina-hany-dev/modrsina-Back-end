using Modrsina.Application.DTOs;
using Modrsina.Domain.Entities;

namespace Modrsina.Application.Mappers
{
    public static class TeacherCodeMapper
    {
        public static TeacherCodeDto ToDto(TeacherCode teacherCode)
        {
            return new TeacherCodeDto
            {
                Code = teacherCode.Code,
                IsActive = teacherCode.IsActive,
                CountOfStudent = teacherCode.CountOfStudent,
                LastActivity = teacherCode.LastActivity
            };
        }
    }
}
