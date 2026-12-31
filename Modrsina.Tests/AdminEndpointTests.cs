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
    public class AdminEndpointTests
        : IClassFixture<WebApplicationFactory<Modrsina.Program>>
    {
        private readonly WebApplicationFactory<Modrsina.Program> _factory;

        public AdminEndpointTests(WebApplicationFactory<Modrsina.Program> factory)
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
            var configuration = factory.Services
                .GetRequiredService<IConfiguration>();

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
                new WebApplicationFactoryClientOptions
                {
                    AllowAutoRedirect = false
                });

            if (token is not null)
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        private static async Task<(UserBase admin, Teacher teacher)> SeedAsync(
            WebApplicationFactory<Modrsina.Program> factory)
        {
            using var scope = factory.Services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<ModrsinadbContext>();

            await context.Database.EnsureCreatedAsync();

            var hasher = new PasswordHasher();

            var admin = UserBase.CreateAdmin(
                "Mina", "Hany", "01000000000", "owner@modrsina.test", "EG",
                hasher.HashPassword("OldPassword1!"));

            var teacher = Teacher.Create(
                "Mona", "Ali", "01000000001", "teacher@modrsina.test",
                hasher.HashPassword("Password1!"), "EG");

            await context.users.AddAsync(admin);
            await context.users.AddAsync(teacher);
            await context.SaveChangesAsync();

            return (admin, teacher);
        }

        [Fact]
        public async Task CreateAdmin_RequiresAToken()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            await SeedAsync(factory);

            var client = ClientWith(factory, null);

            var response = await client.PostAsJsonAsync("/api/Admin", new
            {
                firstName = "Nour",
                lastName = "Hassan",
                email = "nour@modrsina.test",
                phoneNumber = "01000000020",
                password = "Password1!"
            });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CreateAdmin_RejectsATeacher()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var (_, teacher) = await SeedAsync(factory);

            var client = ClientWith(factory, TokenFor(factory, teacher.Id, "Teacher"));

            var response = await client.PostAsJsonAsync("/api/Admin", new
            {
                firstName = "Nour",
                lastName = "Hassan",
                email = "nour@modrsina.test",
                phoneNumber = "01000000020",
                password = "Password1!"
            });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task CreateAdmin_CreatesTheAdmin()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var (admin, _) = await SeedAsync(factory);

            var client = ClientWith(factory, TokenFor(factory, admin.Id, "Admin"));

            var response = await client.PostAsJsonAsync("/api/Admin", new
            {
                firstName = "Nour",
                lastName = "Hassan",
                email = "nour@modrsina.test",
                phoneNumber = "01000000020",
                password = "Password1!"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            using var scope = factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ModrsinadbContext>();

            var created = await context.users
                .FirstOrDefaultAsync(x => x.Email == "nour@modrsina.test");

            Assert.NotNull(created);
            Assert.Equal(Roles.Admin, created!.Role);
        }

        [Fact]
        public async Task CreateAdmin_WithMissingNames_UsesTheSharedErrorShape()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var (admin, _) = await SeedAsync(factory);

            var client = ClientWith(factory, TokenFor(factory, admin.Id, "Admin"));

            var response = await client.PostAsJsonAsync("/api/Admin", new
            {
                email = "nour@modrsina.test",
                password = "Password1!"
            });

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<ErrorBody>();

            Assert.NotNull(body);
            Assert.Equal(400, body!.StatusCode);
            Assert.False(string.IsNullOrWhiteSpace(body.Message));
        }

        [Fact]
        public async Task ChangeCredentials_UpdatesTheLogin()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var (admin, _) = await SeedAsync(factory);

            var client = ClientWith(factory, TokenFor(factory, admin.Id, "Admin"));

            var response = await client.PutAsJsonAsync("/api/Admin/me/credentials", new
            {
                email = "new-owner@modrsina.test",
                phoneNumber = "01000000030",
                currentPassword = "OldPassword1!",
                newPassword = "NewPassword1!"
            });

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            using var scope = factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ModrsinadbContext>();

            var saved = await context.users
                .FirstAsync(x => x.Id == admin.Id);

            Assert.Equal("new-owner@modrsina.test", saved.Email);
            Assert.Equal("01000000030", saved.PhoneNumber);
        }

        [Fact]
        public async Task Plans_And_Additions_AreManagedByAnAdmin()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var (admin, _) = await SeedAsync(factory);

            var client = ClientWith(factory, TokenFor(factory, admin.Id, "Admin"));

            var planResponse = await client.PostAsJsonAsync("/api/Plan/plan", new
            {
                title = "Plus",
                space = 5,
                price = 300,
                countOfStudent = 50,
                viewControl = false,
                viewsForEachVedio = 0,
                durationInDays = 30
            });

            Assert.Equal(HttpStatusCode.OK, planResponse.StatusCode);

            var plan = await planResponse.Content.ReadFromJsonAsync<PlanBody>();
            Assert.NotNull(plan);

            var planList = await client.GetAsync("/api/Plan");
            Assert.Equal(HttpStatusCode.OK, planList.StatusCode);

            var updateResponse = await client.PutAsJsonAsync("/api/Plan/plan", new
            {
                id = plan!.Id,
                title = "Plus yearly",
                space = 10,
                price = 500,
                countOfStudent = 80,
                viewControl = false,
                viewsForEachVedio = 0,
                durationInDays = 365
            });

            Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

            var deleteResponse = await client.DeleteAsync($"/api/Plan/plan/{plan.Id}");
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

            var additionResponse = await client.PostAsJsonAsync("/api/Addition", new
            {
                count = 50,
                price = 100,
                additionType = 2
            });

            Assert.Equal(HttpStatusCode.OK, additionResponse.StatusCode);

            var addition = await additionResponse.Content.ReadFromJsonAsync<AdditionBody>();
            Assert.NotNull(addition);

            var additionUpdate = await client.PutAsJsonAsync("/api/Addition", new
            {
                id = addition!.Id,
                count = 100,
                price = 250,
                additionType = 2
            });

            Assert.Equal(HttpStatusCode.OK, additionUpdate.StatusCode);

            var additionDelete = await client.DeleteAsync($"/api/Addition/{addition.Id}");
            Assert.Equal(HttpStatusCode.NoContent, additionDelete.StatusCode);
        }

        private sealed class ErrorBody
        {
            public int StatusCode { get; set; }
            public string Message { get; set; } = string.Empty;
        }

        private sealed class PlanBody
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
        }

        private sealed class AdditionBody
        {
            public int Id { get; set; }
        }
    }
}
