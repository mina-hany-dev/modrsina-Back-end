using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class AdditionTests
    {
        private static CreateAdditionRequestDto Request(
            int additionId,
            bool withScreenshot = true)
        {
            return new CreateAdditionRequestDto
            {
                AdditionId = additionId,
                PriceImg = withScreenshot
                    ? new FakeImageFile("receipt.png", "image/png")
                    : null
            };
        }

        private static async Task<TestDatabase> SetupActivePlanAsync()
        {
            var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync("Plus", 300, 30);

            teacher.IncreaseWallet(500);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);
            await services.WalletService.BuyPlanAsync(plan.Id);

            return db;
        }

        [Fact]
        public async Task Create_StoresAddition()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            var result = await services.AdditionService.CreateAsync(new AddAdditionDto
            {
                Count = 100,
                Price = 250,
                AdditionType = AdditionType.Space
            });

            Assert.True(result.Id > 0);
            Assert.Equal(100, result.Count);
            Assert.Equal(250, result.Price);
            Assert.Equal(AdditionType.Space, result.AdditionType);
            Assert.Single(db.Context.Additions);
        }

        [Fact]
        public async Task Create_RejectsTeacher()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.AdditionService.CreateAsync(new AddAdditionDto
                {
                    Count = 10,
                    Price = 50,
                    AdditionType = AdditionType.Students
                }));

            Assert.Empty(db.Context.Additions);
        }

        [Fact]
        public async Task Create_RejectsInvalidCountAndPrice()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.AdditionService.CreateAsync(new AddAdditionDto
                {
                    Count = 0,
                    Price = 50,
                    AdditionType = AdditionType.Students
                }));

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.AdditionService.CreateAsync(new AddAdditionDto
                {
                    Count = 10,
                    Price = -1,
                    AdditionType = AdditionType.Students
                }));
        }

        [Fact]
        public async Task Create_StoresPendingAdditionRequest()
        {
            await using var db = await SetupActivePlanAsync();
            var teacher = db.Context.users.OfType<Modrsina.Domain.Entities.Teacher>().Single();
            var addition = await db.AddAdditionAsync(AdditionType.Students, 50, 100);

            var services = new TestServices(db, teacher.Id);

            var result = await services.PurchaseRequestService
                .CreateAdditionRequestAsync(Request(addition.Id));

            Assert.Equal(RequestsTypes.BuyAdditionThing, result.RequestsType);
            Assert.Equal(addition.Id, result.TargetId);
            Assert.Equal(100, result.Price);
            Assert.Equal(State.pending, result.State);
            Assert.StartsWith("/payments/", result.PriceImg);
        }

        [Fact]
        public async Task Create_RejectsMissingScreenshot()
        {
            await using var db = await SetupActivePlanAsync();
            var teacher = db.Context.users.OfType<Modrsina.Domain.Entities.Teacher>().Single();
            var addition = await db.AddAdditionAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.PurchaseRequestService
                    .CreateAdditionRequestAsync(Request(addition.Id, false)));
        }

        [Fact]
        public async Task Create_RejectsUnknownAddition()
        {
            await using var db = await SetupActivePlanAsync();
            var teacher = db.Context.users.OfType<Modrsina.Domain.Entities.Teacher>().Single();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                services.PurchaseRequestService.CreateAdditionRequestAsync(Request(999)));
        }

        [Fact]
        public async Task Approve_AppliesAdditionToActivePlan()
        {
            await using var db = await SetupActivePlanAsync();
            var teacher = db.Context.users.OfType<Modrsina.Domain.Entities.Teacher>().Single();
            var admin = await db.AddAdminAsync();
            var addition = await db.AddAdditionAsync(AdditionType.Students, 50, 100);

            var teacherServices = new TestServices(db, teacher.Id);
            var request = await teacherServices.PurchaseRequestService
                .CreateAdditionRequestAsync(Request(addition.Id));

            var planBefore = await db.TeacherPlans
                .GetTeacherPlanIdByTeacherId(teacher.Id);

            var studentsBefore = planBefore!.CountOfStudent;

            var adminServices = new TestServices(db, admin.Id);
            var approved = await adminServices.PurchaseRequestService
                .ApproveAsync(request.Id);

            Assert.Equal(State.Approved, approved.State);

            var planAfter = await db.TeacherPlans
                .GetTeacherPlanIdByTeacherId(teacher.Id);

            Assert.Equal(studentsBefore + 50, planAfter!.CountOfStudent);

            var teacherAddition = Assert.Single(db.Context.TeacherAdditions);
            Assert.Equal(addition.Id, teacherAddition.AdditionId);
            Assert.Equal(50, teacherAddition.Count);
        }

        [Fact]
        public async Task Approve_RejectsTeacherWithoutActivePlan()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var admin = await db.AddAdminAsync();
            var addition = await db.AddAdditionAsync();

            var teacherServices = new TestServices(db, teacher.Id);
            var request = await teacherServices.PurchaseRequestService
                .CreateAdditionRequestAsync(Request(addition.Id));

            var adminServices = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                adminServices.PurchaseRequestService.ApproveAsync(request.Id));

            Assert.Empty(db.Context.TeacherAdditions);
        }

        [Fact]
        public async Task Reject_LeavesPlanUntouched()
        {
            await using var db = await SetupActivePlanAsync();
            var teacher = db.Context.users.OfType<Modrsina.Domain.Entities.Teacher>().Single();
            var admin = await db.AddAdminAsync();
            var addition = await db.AddAdditionAsync(AdditionType.Space, 20, 100);

            var teacherServices = new TestServices(db, teacher.Id);
            var request = await teacherServices.PurchaseRequestService
                .CreateAdditionRequestAsync(Request(addition.Id));

            var adminServices = new TestServices(db, admin.Id);
            var rejected = await adminServices.PurchaseRequestService
                .RejectAsync(request.Id);

            Assert.Equal(State.NotApprove, rejected.State);
            Assert.Empty(db.Context.TeacherAdditions);
        }

        [Fact]
        public async Task Pending_ListsAdditionRequests()
        {
            await using var db = await SetupActivePlanAsync();
            var teacher = db.Context.users.OfType<Modrsina.Domain.Entities.Teacher>().Single();
            var admin = await db.AddAdminAsync();
            var addition = await db.AddAdditionAsync(AdditionType.Students, 50, 100);

            var teacherServices = new TestServices(db, teacher.Id);
            await teacherServices.PurchaseRequestService
                .CreateAdditionRequestAsync(Request(addition.Id));

            var adminServices = new TestServices(db, admin.Id);
            var pending = await adminServices.PurchaseRequestService.GetPendingAsync();

            var item = Assert.Single(pending);
            Assert.Equal(RequestsTypes.BuyAdditionThing, item.RequestsType);
            Assert.Equal(100, item.Price);
        }
    }
}
