using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Infrastructure.ServiceImplementation;
using Xunit;

namespace Modrsina.Tests
{
    public class PasswordResetTests
    {
        [Fact]
        public async Task AdminIssuesATemporaryPasswordThatMustBeChanged()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var admin = await db.AddAdminAsync();

            var services = new TestServices(db, admin.Id);

            var result = await services.PasswordResetService
                .IssueTemporaryPasswordAsync(teacher.PublicId);

            var hasher = new PasswordHasher();

            Assert.True(result.MustChangePassword);
            Assert.True(hasher.CheckPassword(result.TemporaryPassword, teacher.HashPassword));
            Assert.True(teacher.MustChangePassword);
        }

        [Fact]
        public async Task IssuingATemporaryPassword_RejectsATeacherCaller()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.PasswordResetService
                    .IssueTemporaryPasswordAsync(teacher.PublicId));
        }

        [Fact]
        public async Task Confirm_SetsTheNewPasswordOnce()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var admin = await db.AddAdminAsync();

            var services = new TestServices(db, admin.Id);

            var token = services.PasswordResetToken.Create(new PasswordResetTicket
            {
                UserId = teacher.Id,
                PasswordFingerprint = PasswordResetFingerprint.Of(teacher.HashPassword),
                ExpiresAt = DateTimeOffset.UtcNow.AddHours(1)
            });

            await services.PasswordResetService.ConfirmAsync(new ConfirmPasswordResetDto
            {
                Token = token,
                NewPassword = "NewPassword1!"
            });

            var hasher = new PasswordHasher();

            Assert.True(hasher.CheckPassword("NewPassword1!", teacher.HashPassword));
            Assert.False(teacher.MustChangePassword);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.PasswordResetService.ConfirmAsync(new ConfirmPasswordResetDto
                {
                    Token = token,
                    NewPassword = "Another1!"
                }));
        }

        [Fact]
        public async Task Confirm_RejectsAnExpiredToken()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var admin = await db.AddAdminAsync();

            var services = new TestServices(db, admin.Id);

            var token = services.PasswordResetToken.Create(new PasswordResetTicket
            {
                UserId = teacher.Id,
                PasswordFingerprint = PasswordResetFingerprint.Of(teacher.HashPassword),
                ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-1)
            });

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.PasswordResetService.ConfirmAsync(new ConfirmPasswordResetDto
                {
                    Token = token,
                    NewPassword = "NewPassword1!"
                }));
        }
    }
}
