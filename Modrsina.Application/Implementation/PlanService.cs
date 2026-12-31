using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class PlanService(
        IPlan planRepo,
        IUserRepo userRepo,
        IJwtTokenService jwtTokenService,
        IUnitOfWork unitOfWork) : IPlanService
    {
        private readonly IPlan _planRepo = planRepo;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<List<PlanDto>> GetAllAsync()
        {
            await GetCurrentAdminAsync();

            var plans = await _planRepo.GetAllAsync();

            return plans.Select(Map).ToList();
        }

        public async Task<PlanDto> CreateAsync(AddPlanDto dto)
        {
            await GetCurrentAdminAsync();

            Plans plan;

            try
            {
                plan = Plans.Create(
                    dto.Title,
                    dto.Space,
                    dto.Price,
                    dto.ViewControl,
                    dto.ExportData,
                    dto.CountOfStudent,
                    dto.DefaultPlan,
                    dto.ExamProctoring,
                    dto.ViewsForEachVedio,
                    dto.DurationInDays);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            await _planRepo.AddAsync(plan);
            await _unitOfWork.SaveChangesAsync();

            return Map(plan);
        }

        public async Task<PlanDto> UpdateAsync(UpdatePlanDto dto)
        {
            await GetCurrentAdminAsync();

            var plan = await _planRepo.GetPlan(dto.Id);

            if (plan is null)
                throw new NotFoundException("Plan not found.");

            try
            {
                plan.UpdateDetails(dto.Title, dto.Space, dto.Price);
                plan.ConfigureDataExport(dto.ExportData);

                if (dto.DurationInDays.HasValue)
                    plan.UpdateDuration(dto.DurationInDays.Value);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            await _planRepo.update(plan);
            await _unitOfWork.SaveChangesAsync();

            return Map(plan);
        }

        public async Task DeleteAsync(int id)
        {
            await GetCurrentAdminAsync();

            var plan = await _planRepo.GetPlan(id);

            if (plan is null)
                throw new NotFoundException("Plan not found.");

            if (plan.defaultPlan)
                throw new BadRequestException("The default plan cannot be deleted.");

            await _planRepo.Remove(id);
            await _unitOfWork.SaveChangesAsync();
        }

        private async Task GetCurrentAdminAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is null || user.Role != Roles.Admin)
                throw new ForbiddenException("Admin account required.");
        }

        private static PlanDto Map(Plans plan)
        {
            return new PlanDto
            {
                Id = plan.Id,
                Title = plan.Title,
                Space = plan.Space,
                Price = plan.Price,
                CountOfStudent = plan.CountOfStudent,
                ViewControl = plan.ViewControl,
                ViewsForEachVedio = plan.ViewsForEachVedio,
                DefaultPlan = plan.defaultPlan,
                ExamProctoring = plan.ExamProctoring,
                ExportData = plan.ExportData,
                DurationInDays = plan.DurationInDays
            };
        }
    }
}
