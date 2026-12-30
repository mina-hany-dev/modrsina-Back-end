using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Modrsina.Infrastructure.ServiceImplementation;
using Xunit;

namespace Modrsina.Tests
{
    public class TeacherFlowTests
    {
        private static FirstLoginDto FirstLogin(Level level)
        {
            var dto = new FirstLoginDto();
            dto.TeacherLevels.Add(new TeacherLevelsdto { Level = level });
            return dto;
        }

        [Fact]
        public async Task FirstLogin_CreatesJoinCodeAffiliateAndPlan()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.AddDefaultPlanAsync();
            var services = new TestServices(db, teacher.Id);

            var result = await services.AccountService.FirstLogin(
                FirstLogin(Level.Primary));

            Assert.True(result);

            var code = await db.TeacherCodes.GetByTeacherIdAsync(teacher.Id);
            Assert.NotNull(code);
            Assert.False(string.IsNullOrWhiteSpace(code!.Code));
            Assert.True(code.IsActive);

            Assert.NotNull(await db.Affiliates.GetByIdAsync(teacher.Id));
            Assert.NotNull(await db.TeacherPlans.GetTeacherPlanIdByTeacherId(teacher.Id));
            Assert.Single(await db.TeacherLevels.GetLevlesByTeacherId(teacher.Id));
        }

        [Fact]
        public async Task FirstLogin_KeepsExistingCodeAndAffiliate()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.AddDefaultPlanAsync();

            await db.TeacherCodes.AddCodeAsync(new TeacherCode("MONA-AAAA", teacher.Id));
            await db.Affiliates.AddAsync(new Affiliate(teacher.Id, "REFCODE1", 10));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await services.AccountService.FirstLogin(FirstLogin(Level.Primary));

            var code = await db.TeacherCodes.GetByTeacherIdAsync(teacher.Id);
            Assert.Equal("MONA-AAAA", code!.Code);

            var affiliate = await db.Affiliates.GetByIdAsync(teacher.Id);
            Assert.Equal("REFCODE1", affiliate!.Code);
            Assert.Single(db.Context.TeacherCodes);
            Assert.Single(db.Context.affiliates);
        }

        [Fact]
        public async Task FirstLogin_ReturnsFalse_WhenTeacherHasNoLevels()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.AddDefaultPlanAsync();
            var services = new TestServices(db, teacher.Id);

            var result = await services.AccountService.FirstLogin(new FirstLoginDto());

            Assert.False(result);
            Assert.Null(await db.TeacherCodes.GetByTeacherIdAsync(teacher.Id));
        }

        [Fact]
        public async Task Login_RejectsStoppedTeacher()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            teacher.Stop();
            await db.Context.SaveChangesAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                services.AccountService.LoginAsync(new LoginDto
                {
                    Login = teacher.Email,
                    Password = "Password1!"
                }));
        }

        [Fact]
        public async Task Login_RejectsBlockedUser()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            teacher.Block();
            await db.Context.SaveChangesAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                services.AccountService.LoginAsync(new LoginDto
                {
                    Login = teacher.Email,
                    Password = "Password1!"
                }));
        }

        [Fact]
        public async Task Login_RejectsDeletedStudent()
        {
            await using var db = new TestDatabase();
            var student = await db.AddStudentAsync();
            student.ChangePassword(new PasswordHasher().HashPassword("Password1!"));
            student.ToggleDeleteUser();
            await db.Context.SaveChangesAsync();
            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                services.AccountService.LoginAsync(new LoginDto
                {
                    Login = student.Email,
                    Password = "Password1!"
                }));
        }

        [Fact]
        public async Task Login_CreatesMissingJoinCode()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            await services.AccountService.LoginAsync(new LoginDto
            {
                Login = teacher.Email,
                Password = "Password1!"
            });

            Assert.NotNull(await db.TeacherCodes.GetByTeacherIdAsync(teacher.Id));
        }

        [Fact]
        public async Task CanAccess_RejectsStoppedTeacher_AndAllowsActiveTeacher()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            Assert.True(await services.UserAccessService.CanAccessAsync(teacher.Id));

            teacher.Stop();
            await db.Context.SaveChangesAsync();

            Assert.False(await services.UserAccessService.CanAccessAsync(teacher.Id));
        }

        [Fact]
        public async Task TeacherPlan_ReturnsActivePlan_NotFirstRow()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var defaultPlan = await db.AddDefaultPlanAsync();

            var expired = TeacherPlan.Create(teacher.Id, defaultPlan.Id, 1, 5, -3, 0);
            await db.TeacherPlans.AddAsync(expired);

            var stopped = TeacherPlan.Create(teacher.Id, defaultPlan.Id, 1, 5, 30, 0);
            stopped.Stop();
            await db.TeacherPlans.AddAsync(stopped);

            var active = TeacherPlan.Create(teacher.Id, defaultPlan.Id, 1, 5, 7, 0);
            await db.TeacherPlans.AddAsync(active);

            await db.Context.SaveChangesAsync();

            var plan = await db.TeacherPlans.GetTeacherPlanIdByTeacherId(teacher.Id);

            Assert.NotNull(plan);
            Assert.Equal(active.Id, plan!.Id);
            Assert.True(plan.IsActive());
        }

        [Fact]
        public async Task TeacherPlan_ReturnsNull_WhenTeacherHasNoPlan()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            Assert.Null(await db.TeacherPlans.GetTeacherPlanIdByTeacherId(teacher.Id));
            Assert.Null(await services.TeacherPlanService.GetTeacherPlan());
        }

        [Fact]
        public async Task Dashboard_WorksWithoutAffiliateOrPlan()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            var dashboard = await services.TeacherDashboardService.GetDashboardTeacherData();

            Assert.Null(dashboard.TeacherPlanDto);
            Assert.Equal(string.Empty, dashboard.TeacherCodesTypes.AffliateCode);
            Assert.Equal(string.Empty, dashboard.TeacherCodesTypes.JoinCode);
            Assert.Empty(dashboard.CoursesCountDto);
        }

        [Fact]
        public async Task Dashboard_ShowsCodesAndPlan_AfterFirstLogin()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.AddDefaultPlanAsync();
            var services = new TestServices(db, teacher.Id);

            await services.AccountService.FirstLogin(FirstLogin(Level.Primary));

            var dashboard = await services.TeacherDashboardService.GetDashboardTeacherData();

            Assert.NotNull(dashboard.TeacherPlanDto);
            Assert.False(string.IsNullOrWhiteSpace(dashboard.TeacherCodesTypes.JoinCode));
            Assert.False(string.IsNullOrWhiteSpace(dashboard.TeacherCodesTypes.AffliateCode));
            Assert.Single(dashboard.CoursesCountDto);
        }

        [Fact]
        public async Task RotateJoinCode_ChangesCode_AndKeepsStudents()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.AddDefaultPlanAsync();
            var services = new TestServices(db, teacher.Id);

            await services.AccountService.FirstLogin(FirstLogin(Level.Primary));
            var before = (await db.TeacherCodes.GetByTeacherIdAsync(teacher.Id))!.Code;

            var rotated = await services.TeacherService.RotateMyJoinCodeAsync();

            Assert.NotEqual(before, rotated.Code);
            Assert.True(rotated.IsActive);
            Assert.Single(db.Context.TeacherCodes);
        }

        [Fact]
        public async Task DeactivateJoinCode_StopsStudentsJoining()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            await db.AddDefaultPlanAsync();

            var teacherServices = new TestServices(db, teacher.Id);
            await teacherServices.AccountService.FirstLogin(FirstLogin(Level.Primary));
            var code = await db.TeacherCodes.GetByTeacherIdAsync(teacher.Id);

            var studentServices = new TestServices(db, student.Id);

            var joined = await studentServices.StudentService.JoinStudent(code!.Code);
            Assert.True(joined.Success);

            await teacherServices.TeacherService.SetMyJoinCodeActiveAsync(false);

            var rejected = await studentServices.StudentService.JoinStudent(code.Code);
            Assert.False(rejected.Success);
        }

        [Fact]
        public async Task GetMyStudents_ReturnsJoinedStudents()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            await db.AddDefaultPlanAsync();

            var teacherServices = new TestServices(db, teacher.Id);
            await teacherServices.AccountService.FirstLogin(FirstLogin(Level.Primary));
            var code = await db.TeacherCodes.GetByTeacherIdAsync(teacher.Id);

            var studentServices = new TestServices(db, student.Id);
            await studentServices.StudentService.JoinStudent(code!.Code);

            var students = await teacherServices.TeacherService.GetMyStudentsAsync();

            var item = Assert.Single(students);
            Assert.Equal(student.PublicId, item.Id);
            Assert.Equal("Sara Adel", item.Name);
        }

        [Fact]
        public async Task Wallet_ReturnsTeacherBalance()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();

            teacher.IncreaseWallet(250);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var wallet = await services.TeacherDashboardService.GetWalletData();

            Assert.Equal(250, wallet.Wallet);
            Assert.Empty(wallet.addedUserByAffiliateDtos);
        }

        [Fact]
        public async Task GetMyStudents_IsEmpty_ForNewTeacher()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            Assert.Empty(await services.TeacherService.GetMyStudentsAsync());
        }
    }
}
