using Modrsina.Application.DTOs;
using Modrsina.Application.DTOs.Dashboard;
using Modrsina.Application.Interface;
using Modrsina.Application.Interface.DashboardInterfaces;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation.DashboardImplementation
{
    public class TeacherDashboardService(
        ITeacherLevel teacherLevel,
        IAffliate affliate,
        IUserRepo userRepo,
        ITeacherCode teacherCode,
        IUserService userService,
        ITeacherPlanService teacherPlanService,
        IUserAffiliate affiliateRepo) : ITeacherDashboardService
    {
        private readonly IUserService _userService = userService;
        private readonly ITeacherPlanService _teacherPlanService = teacherPlanService;
        private readonly ITeacherCode _teacherCode = teacherCode;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly IAffliate _affliate = affliate;
        private readonly IUserAffiliate _affliateRepo = affiliateRepo;
        private readonly ITeacherLevel _teacherLevel = teacherLevel;

        public async Task<DashboardTeacherdto> GetDashboardTeacherData()
        {
            // Get current user
            var userTeacher = await _userService.GetUserData();

            if (userTeacher is not TeacherDto teacherDto)
                throw new InvalidOperationException("Current user is not a teacher.");

            // Get teacher ID
            var userId = await _userRepo.GetIdByPublicId(userTeacher.PublicId);

            if (userId == null)
                throw new InvalidOperationException("Teacher not found.");

            // Get teacher plan
            var teacherPlan = await _teacherPlanService.GetTeacherPlan();

            // Get teacher codes
            var teacherCode = await _teacherCode.GetCode(userId.Value);
            var teacherAffiliate = await _affliate.GetByIdAsync(userId.Value);

            var teacherCodesTypes = new TeacherCodesTypes
            {
                JoinCode = teacherCode,
                AffliateCode = teacherAffiliate?.Code ?? string.Empty
            };

            // Get teacher levels
            var teacherLevels = await _teacherLevel.GetLevlesByTeacherId(userId.Value);

            var dtoTeacherLevels = TeacherLevelsMapper.ToDtoList(teacherLevels);

            return new DashboardTeacherdto
            {
                TeacherDto = teacherDto,
                TeacherPlanDto = teacherPlan,
                TeacherCodesTypes = teacherCodesTypes,
                CoursesCountDto = dtoTeacherLevels
            };
        }
        public async Task<WalletDataDto> GetWalletData()
        {
            // Get current user
            var userTeacher = await _userService.GetUserData();

            if (userTeacher is not TeacherDto teacherDto)
                throw new InvalidOperationException("Current user is not a teacher.");

            // Get teacher ID
            var userId = await _userRepo.GetIdByPublicId(userTeacher.PublicId);

            if (userId == null)
                throw new InvalidOperationException("Teacher not found.");

            // Get users added by teacher affiliate
            var newUsers = await _affliateRepo.GetByOldUserIdAsync(userId.Value);

            // Map data
            var addedUsers = new List<AddedUserByAffiliateDto>();

            foreach (var user in newUsers)
            {
                var oldUser = await _userRepo.GetByIdAsync(user.OldUserId);

                if (oldUser is null)
                    continue;

                addedUsers.Add(new AddedUserByAffiliateDto
                {
                    DidBugPlan = user.Buy,
                    JoinAt = oldUser.RegisterIn,
                    MyRefund = user.incomeFromThisAffiliate,
                    Name = oldUser.FirstName + " " + oldUser.LastName
                });
            }

            return new WalletDataDto
            {
                Wallet = teacherDto.Wallet,
                addedUserByAffiliateDtos = addedUsers
            };
        }
    }
}
