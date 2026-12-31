using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Modrsina.Infrastructure.Data;
using Modrsina.Infrastructure.ServiceImplementation;
using Xunit;

namespace Modrsina.Tests
{
    public class TeacherCourseEndpointTests
        : IClassFixture<WebApplicationFactory<Modrsina.Program>>
    {
        private readonly WebApplicationFactory<Modrsina.Program> _factory;

        public TeacherCourseEndpointTests(WebApplicationFactory<Modrsina.Program> factory)
        {
            _factory = factory;
        }

        private WebApplicationFactory<Modrsina.Program> CreateFactory(
            SqliteConnection connection)
        {
            return _factory.WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");

                builder.ConfigureServices(services =>
                {
                    var registered = services
                        .Where(x =>
                            x.ServiceType == typeof(DbContextOptions)
                            || x.ServiceType == typeof(DbContextOptions<ModrsinadbContext>)
                            || x.ServiceType == typeof(ModrsinadbContext))
                        .ToList();

                    foreach (var descriptor in registered)
                        services.Remove(descriptor);

                    services.AddDbContext<ModrsinadbContext>(options =>
                        options.UseSqlite(connection));
                });
            });
        }

        private static string TokenFor(
            WebApplicationFactory<Modrsina.Program> factory,
            int userId,
            string role)
        {
            var configuration = factory.Services.GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                configuration["JwtSettings:SecretKey"]!));

            var token = new JwtSecurityToken(
                issuer: configuration["JwtSettings:Issuer"],
                audience: configuration["JwtSettings:Audience"],
                claims: new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                    new Claim(ClaimTypes.Role, role)
                },
                expires: DateTime.UtcNow.AddMinutes(10),
                signingCredentials: new SigningCredentials(
                    key, SecurityAlgorithms.HmacSha256));

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static HttpClient ClientWith(
            WebApplicationFactory<Modrsina.Program> factory,
            string? token)
        {
            var client = factory.CreateClient(
                new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            if (token is not null)
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        private static async Task<(UserBase admin, Teacher teacher, Course course)> SeedAsync(
            WebApplicationFactory<Modrsina.Program> factory)
        {
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ModrsinadbContext>();

            await context.Database.EnsureCreatedAsync();

            var hasher = new PasswordHasher();

            var admin = UserBase.CreateAdmin(
                "Mina", "Hany", "01000000000", "owner@modrsina.test", "EG",
                hasher.HashPassword("Password1!"));

            var teacher = Teacher.Create(
                "Mona", "Ali", "01000000001", "teacher@modrsina.test",
                hasher.HashPassword("Password1!"), "EG");

            await context.users.AddAsync(admin);
            await context.users.AddAsync(teacher);
            await context.SaveChangesAsync();

            await context.TeacherLevels.AddAsync(new TeacherLevels(Level.Primary, teacher.Id));

            var course = Course.Create("Math", "Primary math", teacher.Id, 100, Level.Primary);

            await context.Courses.AddAsync(course);
            await context.SaveChangesAsync();

            return (admin, teacher, course);
        }

        private static MultipartFormDataContent FileContent(string name)
        {
            var content = new MultipartFormDataContent();
            var file = new ByteArrayContent(new byte[] { 1, 2, 3 });

            file.Headers.ContentType = new MediaTypeHeaderValue("image/png");
            content.Add(file, name, "image.png");

            return content;
        }

        [Fact]
        public async Task TeacherProfileEndpoints_Work()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var (_, teacher, _) = await SeedAsync(factory);

            var client = ClientWith(factory, TokenFor(factory, teacher.Id, "Teacher"));

            var me = await client.GetAsync("/api/Teacher/me");
            Assert.Equal(HttpStatusCode.OK, me.StatusCode);

            var updated = await client.PatchAsJsonAsync("/api/Teacher/me", new
            {
                firstName = "Mona",
                lastName = "Samir",
                email = "teacher@modrsina.test",
                phoneNumber = "01000000088"
            });

            Assert.Equal(HttpStatusCode.OK, updated.StatusCode);

            var password = await client.PutAsJsonAsync("/api/Teacher/me/password", new
            {
                currentPassword = "Password1!",
                newPassword = "NewPassword1!"
            });

            Assert.Equal(HttpStatusCode.NoContent, password.StatusCode);

            var avatar = await client.PutAsync(
                "/api/Teacher/me/avatar", FileContent("file"));

            Assert.Equal(HttpStatusCode.OK, avatar.StatusCode);

            var levels = await client.GetAsync("/api/Teacher/levels");
            Assert.Equal(HttpStatusCode.OK, levels.StatusCode);

            var added = await client.PostAsJsonAsync("/api/Teacher/levels", new
            {
                level = 3
            });

            Assert.Equal(HttpStatusCode.OK, added.StatusCode);

            var removed = await client.DeleteAsync("/api/Teacher/levels/Secondary");
            Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        }

        [Fact]
        public async Task TeacherProfile_RequiresAToken()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            await SeedAsync(factory);

            var client = ClientWith(factory, null);

            var response = await client.GetAsync("/api/Teacher/me");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CourseLifecycleEndpoints_Work()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var (admin, teacher, course) = await SeedAsync(factory);

            var teacherClient = ClientWith(factory, TokenFor(factory, teacher.Id, "Teacher"));

            var closed = await teacherClient.PutAsJsonAsync(
                $"/api/Course/{course.PublicId}/closed",
                new { closed = true });

            Assert.Equal(HttpStatusCode.OK, closed.StatusCode);

            var image = await teacherClient.PutAsync(
                $"/api/Course/{course.PublicId}/image", FileContent("file"));

            Assert.Equal(HttpStatusCode.OK, image.StatusCode);

            var students = await teacherClient.GetAsync(
                $"/api/Course/{course.PublicId}/students");

            Assert.Equal(HttpStatusCode.OK, students.StatusCode);

            var blockedByTeacher = await teacherClient.PutAsJsonAsync(
                $"/api/Course/{course.PublicId}/blocked",
                new { blocked = true });

            Assert.Equal(HttpStatusCode.Forbidden, blockedByTeacher.StatusCode);

            var adminClient = ClientWith(factory, TokenFor(factory, admin.Id, "Admin"));

            var blocked = await adminClient.PutAsJsonAsync(
                $"/api/Course/{course.PublicId}/blocked",
                new { blocked = true });

            Assert.Equal(HttpStatusCode.OK, blocked.StatusCode);
        }

        [Fact]
        public async Task PasswordResetEndpoints_Work()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var (admin, teacher, _) = await SeedAsync(factory);

            var adminClient = ClientWith(factory, TokenFor(factory, admin.Id, "Admin"));

            var issued = await adminClient.PostAsync(
                $"/api/PasswordReset/teacher/{teacher.PublicId}", null);

            Assert.Equal(HttpStatusCode.OK, issued.StatusCode);

            var body = await issued.Content.ReadFromJsonAsync<TemporaryPasswordBody>();

            Assert.NotNull(body);
            Assert.True(body!.MustChangePassword);
            Assert.False(string.IsNullOrWhiteSpace(body.TemporaryPassword));

            var anonymous = ClientWith(factory, null);

            var confirm = await anonymous.PostAsJsonAsync("/api/PasswordReset/confirm", new
            {
                token = "not-a-token",
                newPassword = "NewPassword1!"
            });

            Assert.Equal(HttpStatusCode.BadRequest, confirm.StatusCode);
        }

        private sealed class TemporaryPasswordBody
        {
            public string TemporaryPassword { get; set; } = string.Empty;
            public bool MustChangePassword { get; set; }
        }
    }
}
