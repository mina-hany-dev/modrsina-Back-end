using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Modrsina.Application.Exceptions;

namespace Modrsina.Application.Implementation
{
    public class StudentService(IUnitOfWork unitOfWork,ITeacherPlan teacherPlan,ITeacherStudent teacherStudent,IUserRepo userRepo,IJwtTokenService jwtTokenService,ITeacherCode teacherCode,ITeacherCodeService teacherCodeService, IPasswordHasher passwordHasher , IAcYearRepo acYearRepo) : IStudentService
    {
        private readonly ITeacherCode _teacherCode = teacherCode;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly ITeacherStudent _TeacherStudent = teacherStudent;
        private readonly ITeacherPlan _teacherPlan = teacherPlan;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IPasswordHasher _passwordHasher = passwordHasher;
        private readonly IAcYearRepo _acYearRepo = acYearRepo;
        public async Task<JoinStudentResultDto> JoinStudent(string code)
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null || user is not Student)
                return new() { Success = false, Message = "Invalid student account." };

            var teacherCode = await _teacherCode.GetTeacherCode(code);

            if (teacherCode == null || !teacherCode.IsActive)
                return new() { Success = false, Message = "Invalid teacher code." };

            var teacher = await _userRepo.GetByIdAsync(teacherCode.TeacherId);

            if (teacher is not Teacher teacherAccount || teacherAccount.IsStop)
                return new() { Success = false, Message = "Teacher is not available." };

            var teacherPlan = await _teacherPlan
                .GetTeacherPlanIdByTeacherId(teacherCode.TeacherId);

            if (teacherPlan == null)
                return new() { Success = false, Message = "Teacher has no plan." };

            if (teacherPlan.IsStop)
                return new() { Success = false, Message = "Teacher plan is stopped." };

            if (teacherPlan.IsExpired())
                return new() { Success = false, Message = "Teacher plan has expired." };

            if (teacherPlan.CurrentCountOfStudent >= teacherPlan.CountOfStudent)
                return new() { Success = false, Message = "Teacher student limit reached." };

            var existingRelation = await _TeacherStudent
                .GetByTeacherAndStudentAsync(teacherCode.TeacherId, userId);

            if (existingRelation != null)
                return new() { Success = false, Message = "You already joined this teacher." };

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var relation = TeacherStudent.Create(teacherCode.TeacherId, userId);

                await _TeacherStudent.AddAsync(relation);

                teacherCode.IncreaseCountOfStudent();
                teacherCode.UpdateActivity();
                teacherPlan.UpdateCurrentCountOfStudent(1);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return new()
                {
                    Success = true,
                    Message = "Joined successfully."
                };
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
        public async Task<List<StudentTeacherDto>> GetMyTeachersAsync()
        {
            var studentId = _jwtTokenService.GetIdByJwt();

            var teachers = await _TeacherStudent
                .GetTeachersByStudentIdAsync(studentId);

            return teachers
                .Select(teacher => new StudentTeacherDto
                {
                    Id = teacher.PublicId,
                    Name = $"{teacher.FirstName} {teacher.LastName}",
                    Avatar = teacher.Img
                })
                .ToList();
        }
        public async Task ChangeMyPasswordAsync(ChangePasswordDto dto)
        {
            var studentId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(studentId);

            if (user is not Student)
                throw new BadRequestException("Invalid student account.");

            if (!_passwordHasher.CheckPassword(dto.CurrentPassword, user.HashPassword))
                throw new BadRequestException("Current password is incorrect.");

            if (dto.NewPassword == dto.CurrentPassword)
                throw new BadRequestException("New password must be different.");

            user.ChangePassword(_passwordHasher.HashPassword(dto.NewPassword));
            user.UpdateRefreshToken(null, null);

            await _unitOfWork.SaveChangesAsync();
        }
        public async Task DeleteMyAccountAsync(DeleteAccountDto dto)
        {
            var studentId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(studentId);

            if (user is not Student || user.IsDeleted)
                throw new BadRequestException("Invalid student account.");

            if (!_passwordHasher.CheckPassword(dto.CurrentPassword, user.HashPassword))
                throw new BadRequestException("Current password is incorrect.");

            user.ToggleDeleteUser();
            user.UpdateRefreshToken(null, null);

            await _unitOfWork.SaveChangesAsync();
        }
        public async Task RemoveMyTeacherAsync(Guid teacherPublicId, RemoveTeacherDto dto)
        {
            var studentId = _jwtTokenService.GetIdByJwt();

            if (await _userRepo.GetByIdAsync(studentId) is not Student student)
                throw new BadRequestException("Invalid student account.");

            if (!_passwordHasher.CheckPassword(dto.CurrentPassword, student.HashPassword))
                throw new BadRequestException("Current password is incorrect.");

            var teacherId = await _userRepo.GetIdByPublicId(teacherPublicId);

            if (teacherId is null ||
                !await _TeacherStudent.ExistsAsync(teacherId.Value, studentId))
                throw new NotFoundException("Teacher not found.");

            await _TeacherStudent.RemoveStudentDataAsync(teacherId.Value, studentId);

            var teacherPlan = await _teacherPlan.GetTeacherPlanIdByTeacherId(teacherId.Value);
            teacherPlan?.DecreaseCurrentCountOfStudent();

            var teacherCode = await _teacherCode.GetByTeacherIdAsync(teacherId.Value);
            teacherCode?.DecreaseCountOfStudent();

            await _unitOfWork.SaveChangesAsync();
        }
        public async Task UpdateMyProfileAsync(UpdateStudentProfileDto dto)
        {
            var studentId = _jwtTokenService.GetIdByJwt();

            if (await _userRepo.GetByIdAsync(studentId) is not Student student)
                throw new BadRequestException("Invalid student account.");

            var email = dto.Email.Trim().ToLowerInvariant();
            var emailChanged = !string.Equals(email, student.Email, StringComparison.OrdinalIgnoreCase);

            if (emailChanged)
            {
                if (string.IsNullOrEmpty(dto.CurrentPassword) ||
                    !_passwordHasher.CheckPassword(dto.CurrentPassword, student.HashPassword))
                    throw new BadRequestException("Current password is incorrect.");

                if (await _userRepo.GetByEmailAsync(email) is not null)
                    throw new ConflictException("Email is already registered.");
            }

            var phoneOwner = await _userRepo.GetByPhoneNumberAsync(dto.PhoneNumber);

            if (phoneOwner is not null && phoneOwner.Id != studentId)
                throw new ConflictException("Phone number is already registered.");

            if (!await _acYearRepo.ExistsAsync(dto.AcYearId, dto.Level))
                throw new BadRequestException("Invalid academic year.");

            student.UpdateName(dto.FirstName, dto.LastName);
            student.UpdatePhoneNumber(dto.PhoneNumber);
            student.UpdateEmail(email);
            student.UpdateStudyInfo(dto.ParentPhoneNumber, dto.Level, dto.AcYearId);

            if (emailChanged)
                student.UpdateRefreshToken(null, null);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
