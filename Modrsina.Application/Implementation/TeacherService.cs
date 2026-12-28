using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation
{
    public class TeacherService(
        IJwtTokenService jwtTokenService,
        IUserRepo userRepo,
        ITeacherStudent teacherStudent,
        ITeacherCode teacherCode,
        ITeacherCodeService teacherCodeService,
        IUnitOfWork unitOfWork) : ITeacherService
    {
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly ITeacherStudent _teacherStudent = teacherStudent;
        private readonly ITeacherCode _teacherCode = teacherCode;
        private readonly ITeacherCodeService _teacherCodeService = teacherCodeService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<TeacherStudentDto>> GetMyStudentsAsync()
        {
            var teacher = await GetCurrentTeacherAsync();

            var relations = await _teacherStudent
                .GetWithStudentsByTeacherIdAsync(teacher.Id);

            return relations
                .Where(x => x.Student is not null)
                .Select(x => new TeacherStudentDto
                {
                    Id = x.Student.PublicId,
                    Name = $"{x.Student.FirstName} {x.Student.LastName}",
                    PhoneNumber = x.Student.PhoneNumber,
                    Level = x.Student.Level,
                    JoinedAt = x.JoinedAt
                })
                .ToList();
        }

        public async Task<TeacherCodeDto> RotateMyJoinCodeAsync()
        {
            var teacher = await GetCurrentTeacherAsync();

            var teacherCode = await _teacherCode.GetByTeacherIdAsync(teacher.Id);

            if (teacherCode is null)
            {
                await _teacherCodeService.AddCodeAsync(teacher);

                var created = await _teacherCode.GetByTeacherIdAsync(teacher.Id);

                if (created is null)
                    throw new NotFoundException("Teacher code not found.");

                return TeacherCodeMapper.ToDto(created);
            }

            var newCode = await _teacherCodeService.CreateUniqueCodeAsync(teacher);

            teacherCode.ChangeCode(newCode);

            await _teacherCode.UpdateAsync(teacherCode);
            await _unitOfWork.SaveChangesAsync();

            return TeacherCodeMapper.ToDto(teacherCode);
        }

        public async Task<TeacherCodeDto> SetMyJoinCodeActiveAsync(bool isActive)
        {
            var teacher = await GetCurrentTeacherAsync();

            var teacherCode = await _teacherCode.GetByTeacherIdAsync(teacher.Id);

            if (teacherCode is null)
                throw new NotFoundException("Teacher code not found.");

            if (isActive)
                teacherCode.Activate();
            else
                teacherCode.Deactivate();

            await _teacherCode.UpdateAsync(teacherCode);
            await _unitOfWork.SaveChangesAsync();

            return TeacherCodeMapper.ToDto(teacherCode);
        }

        private async Task<Teacher> GetCurrentTeacherAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Teacher teacher)
                throw new ForbiddenException("Teacher account required.");

            return teacher;
        }
    }
}
