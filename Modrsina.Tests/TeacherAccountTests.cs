using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Modrsina.Infrastructure.ServiceImplementation;
using Xunit;

namespace Modrsina.Tests
{
    public class TeacherAccountTests
    {
        private static async Task<Teacher> SeedTeacherAsync(TestDatabase db)
        {
            var teacher = await db.AddTeacherAsync();
            teacher.ChangePassword(new PasswordHasher().HashPassword("Password1!"));
            await db.Context.SaveChangesAsync();

            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Primary, teacher.Id));
            await db.Context.SaveChangesAsync();

            return teacher;
        }

        [Fact]
        public async Task ChangeMyPassword_StoresANewHash()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);

            var services = new TestServices(db, teacher.Id);

            await services.TeacherService.ChangeMyPasswordAsync(new ChangePasswordDto
            {
                CurrentPassword = "Password1!",
                NewPassword = "NewPassword1!"
            });

            var hasher = new PasswordHasher();

            Assert.True(hasher.CheckPassword("NewPassword1!", teacher.HashPassword));
            Assert.Null(teacher.RefToken);
        }

        [Fact]
        public async Task ChangeMyPassword_RejectsAWrongCurrentPassword()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.TeacherService.ChangeMyPasswordAsync(new ChangePasswordDto
                {
                    CurrentPassword = "Wrong1!",
                    NewPassword = "NewPassword1!"
                }));
        }

        [Fact]
        public async Task UpdateMyProfile_ChangesNameAndPhone()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);

            var services = new TestServices(db, teacher.Id);

            var profile = await services.TeacherService.UpdateMyProfileAsync(
                new UpdateTeacherProfileDto
                {
                    FirstName = "Mona",
                    LastName = "Samir",
                    Email = "teacher@modrsina.test",
                    PhoneNumber = "01000000077"
                });

            Assert.Equal("Samir", profile.LastName);
            Assert.Equal("01000000077", profile.PhoneNumber);
        }

        [Fact]
        public async Task UpdateMyProfile_RequiresThePasswordToChangeTheEmail()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.TeacherService.UpdateMyProfileAsync(new UpdateTeacherProfileDto
                {
                    FirstName = "Mona",
                    LastName = "Ali",
                    Email = "another@modrsina.test",
                    PhoneNumber = "01000000001"
                }));
        }

        [Fact]
        public async Task SetMyAvatar_StoresTheImagePath()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);

            var services = new TestServices(db, teacher.Id);

            var profile = await services.TeacherService.SetMyAvatarAsync(
                new FakeImageFile("avatar.png", "image/png"));

            Assert.Equal("/avatars/stored.png", profile.Img);
            Assert.Equal("/avatars/stored.png", teacher.Img);
        }

        [Fact]
        public async Task SetMyAvatar_RejectsSomethingThatIsNotAnImage()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.TeacherService.SetMyAvatarAsync(
                    new FakeImageFile("notes.pdf", "application/pdf")));
        }

        [Fact]
        public async Task Levels_CanBeAddedAndRemoved()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);

            var services = new TestServices(db, teacher.Id);

            var added = await services.TeacherService.AddMyLevelAsync(
                new AddTeacherLevelDto { Level = Level.Secondary });

            Assert.Equal(Level.Secondary, added.Level);

            var levels = await services.TeacherService.GetMyLevelsAsync();

            Assert.Equal(2, levels.Count);

            await services.TeacherService.RemoveMyLevelAsync(Level.Secondary);

            Assert.Single(await services.TeacherService.GetMyLevelsAsync());
        }

        [Fact]
        public async Task Levels_RejectADuplicate()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ConflictException>(() =>
                services.TeacherService.AddMyLevelAsync(
                    new AddTeacherLevelDto { Level = Level.Primary }));
        }

        [Fact]
        public async Task Levels_RejectRemovingTheLastOne()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.TeacherService.RemoveMyLevelAsync(Level.Primary));
        }

        [Fact]
        public async Task Levels_RejectRemovingALevelThatHasCourses()
        {
            await using var db = new TestDatabase();
            var teacher = await SeedTeacherAsync(db);
            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Secondary, teacher.Id));
            await db.Context.SaveChangesAsync();

            var secondary = await db.TeacherLevels
                .GetByTeacherIdAndLevelAsync(teacher.Id, Level.Secondary);
            secondary!.IncreaseCountOfCourses();
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.TeacherService.RemoveMyLevelAsync(Level.Secondary));
        }
    }
}
