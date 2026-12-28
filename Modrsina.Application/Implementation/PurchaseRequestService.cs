using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Domain.enums;

namespace Modrsina.Application.Implementation
{
    public class PurchaseRequestService(
        IJwtTokenService jwtTokenService,
        IUserRepo userRepo,
        IRequestsRepo requestsRepo,
        IPlan planRepo,
        ICourse courseRepo,
        ITeacherPlan teacherPlanRepo,
        ICourseEnrollmentRepo enrollmentRepo,
        IFileStorageService fileStorageService,
        IUnitOfWork unitOfWork) : IPurchaseRequestService
    {
        private const string PaymentFolder = "payments";

        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IRequestsRepo _requestsRepo = requestsRepo;
        private readonly IPlan _planRepo = planRepo;
        private readonly ICourse _courseRepo = courseRepo;
        private readonly ITeacherPlan _teacherPlanRepo = teacherPlanRepo;
        private readonly ICourseEnrollmentRepo _enrollmentRepo = enrollmentRepo;
        private readonly IFileStorageService _fileStorageService = fileStorageService;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<PurchaseRequestDto> CreatePlanRequestAsync(CreatePlanRequestDto dto)
        {
            var teacher = await GetCurrentTeacherAsync();

            var plan = await _planRepo.GetPlan(dto.PlanId);

            if (plan is null)
                throw new NotFoundException("Plan not found.");

            if (plan.defaultPlan)
                throw new BadRequestException(
                    "The default plan is activated without a request.");

            var priceImgPath = await SavePaymentProofAsync(dto.PriceImg);

            var request = new Requests(
                teacher.Id,
                priceImgPath,
                plan.Id,
                RequestsTypes.UpgradePlan);

            await _requestsRepo.AddAsync(request);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(request, plan.Title, plan.Price);
        }

        public async Task<PurchaseRequestDto> CreateCourseRequestAsync(CreateCoursePurchaseDto dto)
        {
            var student = await GetCurrentStudentAsync();

            var courseId = await _courseRepo
                .GetCourseIdByPublicIdAsync(dto.CoursePublicId);

            if (courseId is null)
                throw new NotFoundException("Course not found.");

            var course = await _courseRepo.GetCourseByIdAsync(courseId.Value);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.IsBlocked || course.Closed)
                throw new BadRequestException("This course is not available.");

            if (await _enrollmentRepo.ExistsAsync(course.Id, student.Id))
                throw new ConflictException("You are already enrolled in this course.");

            var priceImgPath = await SavePaymentProofAsync(dto.PriceImg);

            var request = new Requests(
                student.Id,
                priceImgPath,
                course.Id,
                RequestsTypes.BuyCourse);

            await _requestsRepo.AddAsync(request);
            await _unitOfWork.SaveChangesAsync();

            return ToDto(request, course.Title, course.Price);
        }

        public async Task<List<PurchaseRequestDto>> GetPendingAsync()
        {
            await GetCurrentAdminAsync();

            var requests = await _requestsRepo.GetPendingRequestsAsync();

            var result = new List<PurchaseRequestDto>();

            foreach (var request in requests)
            {
                var target = await DescribeTargetAsync(request);

                if (target is null)
                    continue;

                result.Add(ToDto(request, target.Value.Title, target.Value.Price));
            }

            return result;
        }

        public async Task<PurchaseRequestDto> ApproveAsync(int requestId)
        {
            await GetCurrentAdminAsync();

            var request = await GetPendingRequestAsync(requestId);

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                var target = await ApplyApprovalAsync(request);

                request.Approve();

                await _unitOfWork.SaveChangesAsync();
                await _unitOfWork.CommitTransactionAsync();

                return ToDto(request, target.Title, target.Price);
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<PurchaseRequestDto> RejectAsync(int requestId)
        {
            await GetCurrentAdminAsync();

            var request = await GetPendingRequestAsync(requestId);

            var target = await DescribeTargetAsync(request);

            try
            {
                request.Reject();
            }
            catch (InvalidOperationException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            await _unitOfWork.SaveChangesAsync();

            return ToDto(
                request,
                target?.Title ?? string.Empty,
                target?.Price ?? 0);
        }

        private async Task<(string Title, decimal Price)> ApplyApprovalAsync(Requests request)
        {
            switch (request.RequestsType)
            {
                case RequestsTypes.UpgradePlan:
                {
                    var plan = await _planRepo.GetPlan(request.ThingBuyId);

                    if (plan is null)
                        throw new NotFoundException("Plan not found.");

                    if (plan.DurationInDays is null || plan.DurationInDays <= 0)
                        throw new BadRequestException(
                            "This plan has no duration configured.");

                    var teacherPlan = TeacherPlan.Create(
                        request.UserId,
                        plan.Id,
                        plan.Space,
                        plan.CountOfStudent,
                        plan.DurationInDays.Value,
                        plan.Price);

                    await _teacherPlanRepo.AddAsync(teacherPlan);

                    return (plan.Title, plan.Price);
                }

                case RequestsTypes.BuyCourse:
                {
                    var course = await _courseRepo.GetCourseByIdAsync(request.ThingBuyId);

                    if (course is null)
                        throw new NotFoundException("Course not found.");

                    var alreadyEnrolled = await _enrollmentRepo
                        .ExistsAsync(course.Id, request.UserId);

                    if (!alreadyEnrolled)
                    {
                        await _enrollmentRepo.AddAsync(
                            CourseEnrollment.Create(course.Id, request.UserId));
                    }

                    return (course.Title, course.Price);
                }

                default:
                    throw new BadRequestException(
                        "This kind of request cannot be approved here.");
            }
        }

        private async Task<(string Title, decimal Price)?> DescribeTargetAsync(Requests request)
        {
            switch (request.RequestsType)
            {
                case RequestsTypes.UpgradePlan:
                {
                    var plan = await _planRepo.GetPlan(request.ThingBuyId);
                    return plan is null ? null : (plan.Title, plan.Price);
                }

                case RequestsTypes.BuyCourse:
                {
                    var course = await _courseRepo.GetCourseByIdAsync(request.ThingBuyId);
                    return course is null ? null : (course.Title, course.Price);
                }

                default:
                    return null;
            }
        }

        private async Task<Requests> GetPendingRequestAsync(int requestId)
        {
            var request = await _requestsRepo.GetByIdAsync(requestId);

            if (request is null)
                throw new NotFoundException("Request not found.");

            if (request.State != State.pending)
                throw new BadRequestException("This request is not pending.");

            return request;
        }

        private async Task<string> SavePaymentProofAsync(IImageFile? priceImg)
        {
            if (priceImg is null || priceImg.Length == 0)
                throw new BadRequestException("Payment screenshot is required.");

            return await _fileStorageService.SaveAsync(priceImg, PaymentFolder);
        }

        private async Task<Teacher> GetCurrentTeacherAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Teacher teacher)
                throw new ForbiddenException("Teacher account required.");

            return teacher;
        }

        private async Task<Student> GetCurrentStudentAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Student student)
                throw new ForbiddenException("Student account required.");

            return student;
        }

        private async Task GetCurrentAdminAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is null || user.Role != Roles.Admin)
                throw new ForbiddenException("Admin account required.");
        }

        private static PurchaseRequestDto ToDto(
            Requests request,
            string title,
            decimal price)
        {
            return new PurchaseRequestDto
            {
                Id = request.Id,
                RequestsType = request.RequestsType,
                TargetId = request.ThingBuyId,
                Title = title,
                Price = price,
                State = request.State,
                PriceImg = request.PriceImg,
                CreatedAt = request.CreatedAt
            };
        }
    }
}
