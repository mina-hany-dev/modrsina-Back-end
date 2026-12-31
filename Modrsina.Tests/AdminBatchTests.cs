using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Modrsina.Infrastructure.Data;
using Modrsina.Infrastructure.ServiceImplementation;
using Xunit;

namespace Modrsina.Tests
{
    public class AdminBatchTests
    {
        private static IConfiguration SeedConfiguration(
            string? email,
            string? password)
        {
            var values = new Dictionary<string, string?>();

            if (email is not null)
                values["AdminSeed:Email"] = email;

            if (password is not null)
                values["AdminSeed:Password"] = password;

            return new ConfigurationBuilder()
                .AddInMemoryCollection(values)
                .Build();
        }

        [Fact]
        public async Task Admin_CreatesAnotherAdminWithAHashedPassword()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();

            var services = new TestServices(db, admin.Id);

            var created = await services.AdminService.CreateAsync(new CreateAdminDto
            {
                FirstName = "Nour",
                LastName = "Hassan",
                Email = "nour@modrsina.test",
                PhoneNumber = "01000000020",
                Password = "Password1!"
            });

            var saved = await db.Users.GetByEmailAsync("nour@modrsina.test");

            Assert.NotNull(saved);
            Assert.Equal(Roles.Admin, saved!.Role);
            Assert.NotEqual("Password1!", saved.HashPassword);
            Assert.Equal("Nour", created.FirstName);
        }

        [Fact]
        public async Task Admin_RejectsAnotherRole()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.AdminService.CreateAsync(new CreateAdminDto
                {
                    FirstName = "Nour",
                    LastName = "Hassan",
                    Email = "nour@modrsina.test",
                    PhoneNumber = "01000000020",
                    Password = "Password1!"
                }));
        }

        [Fact]
        public async Task Admin_RejectsADuplicateEmail()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();

            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<ConflictException>(() =>
                services.AdminService.CreateAsync(new CreateAdminDto
                {
                    FirstName = "Nour",
                    LastName = "Hassan",
                    Email = "admin@modrsina.test",
                    PhoneNumber = "01000000020",
                    Password = "Password1!"
                }));
        }

        [Fact]
        public async Task Admin_ChangesItsLoginAndPassword()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            admin.ChangePassword(new PasswordHasher().HashPassword("OldPassword1!"));

            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, admin.Id);

            var updated = await services.AdminService.ChangeCredentialsAsync(
                new ChangeAdminCredentialsDto
                {
                    Email = "owner@modrsina.test",
                    PhoneNumber = "01000000030",
                    CurrentPassword = "OldPassword1!",
                    NewPassword = "NewPassword1!"
                });

            Assert.Equal("owner@modrsina.test", updated.Email);

            var hasher = new PasswordHasher();

            Assert.True(hasher.CheckPassword("NewPassword1!", admin.HashPassword));
            Assert.Equal("01000000030", admin.PhoneNumber);
        }

        [Fact]
        public async Task Admin_RejectsAWrongCurrentPassword()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            admin.ChangePassword(new PasswordHasher().HashPassword("OldPassword1!"));

            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.AdminService.ChangeCredentialsAsync(
                    new ChangeAdminCredentialsDto
                    {
                        Email = "owner@modrsina.test",
                        CurrentPassword = "WrongPassword1!"
                    }));
        }

        [Fact]
        public async Task Plan_CreatesUpdatesAndDeletes()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();

            var services = new TestServices(db, admin.Id);

            var created = await services.PlanService.CreateAsync(new AddPlanDto
            {
                Title = "Plus",
                Space = 5,
                Price = 300,
                CountOfStudent = 50,
                ViewControl = false,
                ViewsForEachVedio = 0,
                DurationInDays = 30
            });

            Assert.True(created.Id > 0);
            Assert.Equal("Plus", created.Title);

            var updated = await services.PlanService.UpdateAsync(new UpdatePlanDto
            {
                Id = created.Id,
                Title = "Plus yearly",
                Space = 10,
                Price = 500,
                CountOfStudent = 80,
                ViewControl = false,
                ViewsForEachVedio = 0,
                DurationInDays = 365
            });

            Assert.Equal("Plus yearly", updated.Title);
            Assert.Equal(365, updated.DurationInDays);

            await services.PlanService.DeleteAsync(created.Id);

            Assert.Empty(await services.PlanService.GetAllAsync());
        }

        [Fact]
        public async Task Plan_RejectsDeletingTheDefaultPlan()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var plan = await db.AddDefaultPlanAsync();

            var services = new TestServices(db, admin.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.PlanService.DeleteAsync(plan.Id));
        }

        [Fact]
        public async Task Addition_UpdatesAndDeletes()
        {
            await using var db = new TestDatabase();
            var admin = await db.AddAdminAsync();
            var addition = await db.AddAdditionAsync();

            var services = new TestServices(db, admin.Id);

            var updated = await services.AdditionService.UpdateAsync(
                new UpdateAdditionDto
                {
                    Id = addition.Id,
                    Count = 100,
                    Price = 250,
                    AdditionType = AdditionType.Students
                });

            Assert.Equal(100, updated.Count);
            Assert.Equal(AdditionType.Students, updated.AdditionType);

            await services.AdditionService.DeleteAsync(addition.Id);

            Assert.Empty(await services.AdditionService.GetAllAsync());
        }

        [Fact]
        public async Task Seeder_CreatesTheFirstAdminFromConfiguration()
        {
            await using var db = new TestDatabase();

            await AdminSeeder.SeedAsync(
                db.Context,
                new PasswordHasher(),
                SeedConfiguration("owner@modrsina.test", "StrongPassword1!"),
                NullLogger.Instance);

            var admin = await db.Users.GetByEmailAsync("owner@modrsina.test");

            Assert.NotNull(admin);
            Assert.Equal(Roles.Admin, admin!.Role);
        }

        [Fact]
        public async Task Seeder_DoesNothingWithoutConfiguration()
        {
            await using var db = new TestDatabase();

            await AdminSeeder.SeedAsync(
                db.Context,
                new PasswordHasher(),
                SeedConfiguration(null, null),
                NullLogger.Instance);

            Assert.Null(await db.Users.GetByEmailAsync("owner@modrsina.test"));
        }

        [Fact]
        public async Task Seeder_DoesNotCreateASecondAdmin()
        {
            await using var db = new TestDatabase();
            await db.AddAdminAsync();

            await AdminSeeder.SeedAsync(
                db.Context,
                new PasswordHasher(),
                SeedConfiguration("owner@modrsina.test", "StrongPassword1!"),
                NullLogger.Instance);

            Assert.Null(await db.Users.GetByEmailAsync("owner@modrsina.test"));
        }
    }
}
