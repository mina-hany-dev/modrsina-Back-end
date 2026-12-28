using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class WalletService(
        IJwtTokenService jwtTokenService,
        IUserRepo userRepo,
        IPlan planRepo,
        IAdditionsRepo additionsRepo,
        ITeacherPlan teacherPlanRepo,
        ITeacherAdditionRepo teacherAdditionRepo,
        IUnitOfWork unitOfWork) : IWalletService
    {
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IPlan _planRepo = planRepo;
        private readonly IAdditionsRepo _additionsRepo = additionsRepo;
        private readonly ITeacherPlan _teacherPlanRepo = teacherPlanRepo;
        private readonly ITeacherAdditionRepo _teacherAdditionRepo = teacherAdditionRepo;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<TeacherPlandto> BuyPlanAsync(int planId)
        {
            var teacher = await GetCurrentTeacherAsync();

            var plan = await _planRepo.GetPlan(planId);

            if (plan is null)
                throw new NotFoundException("Plan not found.");

            if (plan.defaultPlan)
                throw new BadRequestException(
                    "The default plan does not need to be bought.");

            if (plan.DurationInDays is null || plan.DurationInDays <= 0)
                throw new BadRequestException("This plan has no duration configured.");

            EnsureBalance(teacher, plan.Price);

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                teacher.DecreaseWallet(plan.Price);

                var teacherPlan = TeacherPlan.Create(
                    teacher.Id,
                    plan.Id,
                    plan.Space,
                    plan.CountOfStudent,
                    plan.DurationInDays.Value,
                    plan.Price);

                teacherPlan.MarkAsFullyPaid();

                await _teacherPlanRepo.AddAsync(teacherPlan);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return TeacherPlanMapper.ToDto(teacherPlan);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<TeacherAdditionDto> BuyAdditionAsync(int additionId)
        {
            var teacher = await GetCurrentTeacherAsync();

            var addition = await _additionsRepo.GetByIdAsync(additionId);

            if (addition is null)
                throw new NotFoundException("Addition not found.");

            var teacherPlan = await _teacherPlanRepo
                .GetTeacherPlanIdByTeacherId(teacher.Id);

            if (teacherPlan is null)
                throw new BadRequestException("Teacher has no active plan.");

            EnsureBalance(teacher, addition.Price);

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                teacher.DecreaseWallet(addition.Price);

                if (addition.AdditionType == AdditionType.Space)
                    teacherPlan.IncreaseSpace(addition.Count);
                else
                    teacherPlan.IncreaseStudentLimit(addition.Count);

                var teacherAddition = new TeacherAddition(
                    teacherPlan.Id,
                    addition.Id,
                    addition.Count,
                    addition.Price);

                await _teacherAdditionRepo.AddAsync(teacherAddition);

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return new TeacherAdditionDto
                {
                    Id = teacherAddition.Id,
                    AdditionId = teacherAddition.AdditionId,
                    Count = teacherAddition.Count,
                    Price = teacherAddition.Price,
                    CreatedAt = teacherAddition.CreatedAt,
                    Wallet = teacher.Wallet
                };
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<List<AdditionDto>> GetAdditionsAsync()
        {
            await GetCurrentTeacherAsync();

            var additions = await _additionsRepo.GetAllAsync();

            return additions
                .Select(x => new AdditionDto
                {
                    Id = x.Id,
                    Count = x.Count,
                    Price = x.Price,
                    AdditionType = x.AdditionType
                })
                .ToList();
        }

        private static void EnsureBalance(Teacher teacher, decimal price)
        {
            if (price <= 0)
                throw new BadRequestException("This item has no price.");

            if (teacher.Wallet < price)
                throw new BadRequestException("Not enough wallet balance.");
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
