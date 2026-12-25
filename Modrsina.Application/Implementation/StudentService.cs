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

namespace Modrsina.Application.Implementation
{
    public class StudentService(IUnitOfWork unitOfWork,ITeacherPlan teacherPlan,ITeacherStudent teacherStudent,IUserRepo userRepo,IJwtTokenService jwtTokenService,ITeacherCode teacherCode,ITeacherCodeService teacherCodeService) : IStudentService
    {
        private readonly ITeacherCode _teacherCode = teacherCode;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly ITeacherStudent _TeacherStudent = teacherStudent;
        private readonly ITeacherPlan _teacherPlan = teacherPlan;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<JoinStudentResultDto> JoinStudent(string code)
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user == null || user is not Student)
                return new() { Success = false, Message = "Invalid student account." };

            var teacherCode = await _teacherCode.GetTeacherCode(code);

            if (teacherCode == null)
                return new() { Success = false, Message = "Invalid teacher code." };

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
    }
}
