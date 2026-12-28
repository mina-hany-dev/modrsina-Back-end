using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class WalletTests
    {
        [Fact]
        public async Task BuyPlan_DeductsWallet_AndActivatesPlan()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync("Plus", 300, 30);

            teacher.IncreaseWallet(500);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var result = await services.WalletService.BuyPlanAsync(plan.Id);

            Assert.Equal(plan.Id, result.PlanId);
            Assert.True(result.TotalPaid);
            Assert.Equal(200, teacher.Wallet);
            Assert.NotNull(await db.TeacherPlans.GetTeacherPlanIdByTeacherId(teacher.Id));
        }

        [Fact]
        public async Task BuyPlan_RejectsInsufficientBalance()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync("Plus", 300, 30);

            teacher.IncreaseWallet(100);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.WalletService.BuyPlanAsync(plan.Id));

            Assert.Equal(100, teacher.Wallet);
            Assert.Null(await db.TeacherPlans.GetTeacherPlanIdByTeacherId(teacher.Id));
        }

        [Fact]
        public async Task BuyPlan_RejectsDefaultPlan()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddDefaultPlanAsync();

            teacher.IncreaseWallet(500);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.WalletService.BuyPlanAsync(plan.Id));
        }

        [Fact]
        public async Task BuyPlan_RejectsPlanWithoutDuration()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync("Legacy", 300, null);

            teacher.IncreaseWallet(500);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.WalletService.BuyPlanAsync(plan.Id));
        }

        [Fact]
        public async Task BuyAddition_IncreasesStudentLimit_AndDeducts()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync("Plus", 300, 30);
            var addition = await db.AddAdditionAsync(AdditionType.Students, 50, 100);

            teacher.IncreaseWallet(500);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);
            await services.WalletService.BuyPlanAsync(plan.Id);

            var result = await services.WalletService.BuyAdditionAsync(addition.Id);

            Assert.Equal(50, result.Count);
            Assert.Equal(100, result.Price);
            Assert.Equal(100, result.Wallet);

            var teacherPlan = await db.TeacherPlans.GetTeacherPlanIdByTeacherId(teacher.Id);
            Assert.Equal(100, teacherPlan!.CountOfStudent);
        }

        [Fact]
        public async Task BuyAddition_IncreasesSpace()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync("Plus", 300, 30);
            var addition = await db.AddAdditionAsync(AdditionType.Space, 10, 50);

            teacher.IncreaseWallet(500);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);
            await services.WalletService.BuyPlanAsync(plan.Id);

            await services.WalletService.BuyAdditionAsync(addition.Id);

            var teacherPlan = await db.TeacherPlans.GetTeacherPlanIdByTeacherId(teacher.Id);
            Assert.Equal(15, teacherPlan!.Space);
            Assert.Equal(150, teacher.Wallet);
        }

        [Fact]
        public async Task BuyAddition_RejectsInsufficientBalance()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var plan = await db.AddPlanAsync("Plus", 300, 30);
            var addition = await db.AddAdditionAsync(AdditionType.Students, 50, 100);

            teacher.IncreaseWallet(300);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);
            await services.WalletService.BuyPlanAsync(plan.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.WalletService.BuyAdditionAsync(addition.Id));

            Assert.Equal(0, teacher.Wallet);
        }

        [Fact]
        public async Task BuyAddition_RejectsWhenTeacherHasNoPlan()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var addition = await db.AddAdditionAsync(AdditionType.Students, 50, 100);

            teacher.IncreaseWallet(500);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.WalletService.BuyAdditionAsync(addition.Id));
        }

        [Fact]
        public async Task GetAdditions_ListsCatalog()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.AddAdditionAsync(AdditionType.Students, 50, 100);
            await db.AddAdditionAsync(AdditionType.Space, 10, 50);

            var services = new TestServices(db, teacher.Id);

            var additions = await services.WalletService.GetAdditionsAsync();

            Assert.Equal(2, additions.Count);
        }
    }
}
