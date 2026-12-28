using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class PlanRequestService(
        IJwtTokenService jwtTokenService,
        IUserRepo userRepo,
        IRequestsRepo requestsRepo,
        IPlan planRepo,
        ITeacherPlan teacherPlanRepo,
        IFileStorageService fileStorageService,
        IUnitOfWork unitOfWork) : IPlanRequestService
    {
        private const string PaymentFolder = "payments";
        private const string TeacherRoleMessage = "Teacher account required.";
        private const string AdminRoleMessage = "Admin account required.";

        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IRequestsRepo _requestsRepo = requestsRepo;
        private readonly IPlan _planRepo = planRepo;
        private readonly ITeacherPlan _teacherPlanRepo = teacherPlanRepo;
        private readonly IFileStorageService _fileStorageService = fileStorageService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<PlanRequestDto> CreateAsync(CreatePlanRequestDto dto)
        {
            var teacher = await GetCurrentTeacherAsync();

            var plan = await _planRepo.GetPlan(dto.PlanId);

            if (plan is null)
                throw new NotFoundException("Plan not found.");

            if (plan.defaultPlan)
                throw new BadRequestException(
                    "The default plan is activated without a request.");

            if (dto.PriceImg is null || dto.PriceImg.Length == 0)
                throw new BadRequestException("Payment screenshot is required.");

            var priceImgPath = await _fileStorageService.SaveAsync(
                dto.PriceImg,
                PaymentFolder);

            var request = new Requests(
                teacher.Id,
                priceImgPath,
                plan.Id,
                RequestsTypes.UpgradePlan);

            await _requestsRepo.AddAsync(request);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(request, plan);
        }

        public async Task<List<PlanRequestDto>> GetPendingAsync()
        {
            await GetCurrentAdminAsync();

            var requests = await _requestsRepo.GetPendingRequestsAsync();

            var result = new List<PlanRequestDto>();

            foreach (var request in requests)
            {
                var plan = await _planRepo.GetPlan(request.ThingBuyId);

                if (plan is null)
                    continue;

                result.Add(ToDto(request, plan));
            }

            return result;
        }

        public async Task<PlanRequestDto> ApproveAsync(int requestId)
        {
            await GetCurrentAdminAsync();

            var request = await _requestsRepo.GetByIdAsync(requestId);

            if (request is null)
                throw new NotFoundException("Request not found.");

            if (request.State != State.pending)
                throw new BadRequestException("This request is not pending.");

            if (request.RequestsType != RequestsTypes.UpgradePlan)
                throw new BadRequestException("This request is not a plan request.");

            var plan = await _planRepo.GetPlan(request.ThingBuyId);

            if (plan is null)
                throw new NotFoundException("Plan not found.");

            if (plan.DurationInDays is null || plan.DurationInDays <= 0)
                throw new BadRequestException(
                    "This plan has no duration configured.");

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var teacherPlan = TeacherPlan.Create(
                    request.UserId,
                    plan.Id,
                    plan.Space,
                    plan.CountOfStudent,
                    plan.DurationInDays.Value,
                    plan.Price);

                await _teacherPlanRepo.AddAsync(teacherPlan);

                request.Approve();

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return ToDto(request, plan);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        private async Task<Teacher> GetCurrentTeacherAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Teacher teacher)
                throw new ForbiddenException(TeacherRoleMessage);

            return teacher;
        }

        private async Task GetCurrentAdminAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is null || user.Role != Roles.Admin)
                throw new ForbiddenException(AdminRoleMessage);
        }

        private static PlanRequestDto ToDto(Requests request, Plans plan)
        {
            return new PlanRequestDto
            {
                Id = request.Id,
                PlanId = plan.Id,
                PlanTitle = plan.Title,
                Price = plan.Price,
                State = request.State,
                PriceImg = request.PriceImg,
                CreatedAt = request.CreatedAt
            };
        }
    }
}
