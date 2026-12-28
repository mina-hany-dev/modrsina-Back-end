using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Xunit;

namespace Modrsina.Tests
{
    public class AccountTokenTests
    {
        private static async Task<LoginResponseDto> LoginAsync(TestServices services)
        {
            return await services.AccountService.LoginAsync(new LoginDto
            {
                Login = "teacher@modrsina.test",
                Password = "Password1!"
            });
        }

        [Fact]
        public async Task Refresh_IssuesNewTokens_AndRotatesTheRefreshToken()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            var login = await LoginAsync(services);

            var refreshed = await services.AccountService.RefreshAsync(
                login.RefreshToken);

            Assert.False(string.IsNullOrWhiteSpace(refreshed.AccessToken));
            Assert.NotEqual(login.RefreshToken, refreshed.RefreshToken);

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                services.AccountService.RefreshAsync(login.RefreshToken));
        }

        [Fact]
        public async Task Refresh_RejectsMissingToken()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                services.AccountService.RefreshAsync(null));
        }

        [Fact]
        public async Task Refresh_RejectsUnknownToken()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                services.AccountService.RefreshAsync("not-a-real-token"));
        }

        [Fact]
        public async Task Refresh_RejectsExpiredToken()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            var login = await LoginAsync(services);

            teacher.UpdateRefreshToken(
                services.Jwt.HashRefreshToken(login.RefreshToken),
                DateTime.UtcNow.AddMinutes(-1));

            await db.Context.SaveChangesAsync();

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                services.AccountService.RefreshAsync(login.RefreshToken));
        }

        [Fact]
        public async Task Refresh_RejectsStoppedTeacher()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            var login = await LoginAsync(services);

            teacher.Stop();
            await db.Context.SaveChangesAsync();

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                services.AccountService.RefreshAsync(login.RefreshToken));
        }

        [Fact]
        public async Task Logout_RevokesTheRefreshToken()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            var login = await LoginAsync(services);

            await services.AccountService.LogoutAsync(login.RefreshToken);

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                services.AccountService.RefreshAsync(login.RefreshToken));
        }

        [Fact]
        public async Task Logout_WithoutToken_DoesNothing()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            var login = await LoginAsync(services);

            await services.AccountService.LogoutAsync(null);

            var refreshed = await services.AccountService.RefreshAsync(
                login.RefreshToken);

            Assert.False(string.IsNullOrWhiteSpace(refreshed.AccessToken));
        }
    }
}
