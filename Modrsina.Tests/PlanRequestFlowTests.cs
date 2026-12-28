using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class PlanRequestFlowTests
    {
        private static CreatePlanRequestDto Request(int planId, bool withScreenshot = true)
        {
            return new CreatePlanRequestDto
            {
                PlanId = planId,
                PriceImg = withScreenshot
                    ? new FakeImageFile("receipt.png", "image/png")
                    : null
            };
        }

        [Fact]
        public async Task Create_StoresPendingRequestWithScreenshot()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync();
            var services = new TestServices(db, teacher.Id);

            var result = await services.PurchaseRequestService.CreatePlanRequestAsync(Request(plan.Id));

            Assert.Equal(State.pending, result.State);
            Assert.Equal(plan.Id, result.TargetId);
            Assert.Equal(300, result.Price);
            Assert.StartsWith("/payments/", result.PriceImg);
            Assert.Equal("payments", services.FileStorage.LastFolder);
            Assert.Single(db.Context.Requests);
        }

        [Fact]
        public async Task Create_RejectsDefaultPlan()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddDefaultPlanAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.PurchaseRequestService.CreatePlanRequestAsync(Request(plan.Id)));
        }

        [Fact]
        public async Task Create_RejectsMissingScreenshot()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.PurchaseRequestService.CreatePlanRequestAsync(Request(plan.Id, false)));
        }

        [Fact]
        public async Task Create_RejectsStudent()
        {
            await using var db = new TestDatabase();
            var student = await db.AddStudentAsync();
            var plan = await db.AddPlanAsync();
            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.PurchaseRequestService.CreatePlanRequestAsync(Request(plan.Id)));
        }

        [Fact]
        public async Task Approve_ActivatesPlanAndMarksRequestApproved()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var admin = await db.AddAdminAsync();
            var plan = await db.AddPlanAsync();

            var teacherServices = new TestServices(db, teacher.Id);
            var created = await teacherServices.PurchaseRequestService.CreatePlanRequestAsync(
                Request(plan.Id));

            var adminServices = new TestServices(db, admin.Id);
            var approved = await adminServices.PurchaseRequestService.ApproveAsync(created.Id);

            Assert.Equal(State.Approved, approved.State);

            var teacherPlan = await db.TeacherPlans.GetTeacherPlanIdByTeacherId(teacher.Id);
            Assert.NotNull(teacherPlan);
            Assert.Equal(plan.Id, teacherPlan!.PlanId);
            Assert.True(teacherPlan.IsActive());
        }

        [Fact]
        public async Task Approve_RejectsPlanWithoutDuration()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var admin = await db.AddAdminAsync();
            var plan = await db.AddPlanAsync("Legacy", 300, null);

            var teacherServices = new TestServices(db, teacher.Id);
            var created = await teacherServices.PurchaseRequestService.CreatePlanRequestAsync(
                Request(plan.Id));

            var adminServices = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                adminServices.PurchaseRequestService.ApproveAsync(created.Id));

            Assert.Null(await db.TeacherPlans.GetTeacherPlanIdByTeacherId(teacher.Id));
        }

        [Fact]
        public async Task Approve_RejectsRequestThatIsNotPending()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var admin = await db.AddAdminAsync();
            var plan = await db.AddPlanAsync();

            var teacherServices = new TestServices(db, teacher.Id);
            var created = await teacherServices.PurchaseRequestService.CreatePlanRequestAsync(
                Request(plan.Id));

            var adminServices = new TestServices(db, admin.Id);
            await adminServices.PurchaseRequestService.ApproveAsync(created.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                adminServices.PurchaseRequestService.ApproveAsync(created.Id));
        }

        [Fact]
        public async Task Approve_RejectsTeacher()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync();

            var teacherServices = new TestServices(db, teacher.Id);
            var created = await teacherServices.PurchaseRequestService.CreatePlanRequestAsync(
                Request(plan.Id));

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                teacherServices.PurchaseRequestService.ApproveAsync(created.Id));
        }

        [Fact]
        public async Task Pending_ReturnsOnlyPendingRequests()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var admin = await db.AddAdminAsync();
            var plan = await db.AddPlanAsync();

            var teacherServices = new TestServices(db, teacher.Id);
            var adminServices = new TestServices(db, admin.Id);

            var first = await teacherServices.PurchaseRequestService.CreatePlanRequestAsync(Request(plan.Id));
            await teacherServices.PurchaseRequestService.CreatePlanRequestAsync(Request(plan.Id));

            Assert.Equal(2, (await adminServices.PurchaseRequestService.GetPendingAsync()).Count);

            await adminServices.PurchaseRequestService.ApproveAsync(first.Id);

            Assert.Single(await adminServices.PurchaseRequestService.GetPendingAsync());
        }
    }
}
