using System.Net;
using System.Net.Http.Json;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Modrsina.Infrastructure.Data;
using Xunit;

namespace Modrsina.Tests
{
    public class AcademicYearEndpointTests
        : IClassFixture<WebApplicationFactory<Modrsina.Program>>
    {
        private readonly WebApplicationFactory<Modrsina.Program> _factory;

        public AcademicYearEndpointTests(
            WebApplicationFactory<Modrsina.Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task AcademicYearEndpoints_AreDocumented()
        {
            var client = _factory
                .WithWebHostBuilder(builder => builder.UseEnvironment("Development"))
                .CreateClient();

            var response = await client.GetAsync("/swagger/v1/swagger.json");

            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("/AcademicYear", body);
        }

        [Fact]
        public async Task GetAll_IsAnonymousAndReturnsMostRecentFirst()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var client = factory.CreateClient(ClientOptions());

            using (var scope = factory.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<ModrsinadbContext>();

                await context.Database.EnsureCreatedAsync();

                await context.AcYear.AddAsync(
                    new AcYear("Grade 1", Level.Primary));
                await context.AcYear.AddAsync(
                    new AcYear("Grade 2", Level.Primary));
                await context.SaveChangesAsync();
            }

            var response = await client.GetAsync("/api/AcademicYear");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var years = await response.Content
                .ReadFromJsonAsync<List<AcademicYearDtoResponse>>();

            Assert.NotNull(years);
            Assert.Equal(2, years!.Count);
            Assert.Equal("Grade 2", years[0].Title);
            Assert.Equal("Grade 1", years[1].Title);
        }

        [Fact]
        public async Task Create_RequiresAToken()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var client = factory.CreateClient(ClientOptions());

            var response = await client.PostAsJsonAsync(
                "/api/AcademicYear",
                new { title = "Grade 3", level = 1 });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Update_RequiresAToken()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var client = factory.CreateClient(ClientOptions());

            var response = await client.PutAsJsonAsync(
                "/api/AcademicYear/1",
                new { title = "Grade 3", level = 1 });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Delete_RequiresAToken()
        {
            await using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            using var factory = CreateFactory(connection);
            var client = factory.CreateClient(ClientOptions());

            var response = await client.DeleteAsync("/api/AcademicYear/1");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        private static WebApplicationFactoryClientOptions ClientOptions()
        {
            return new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            };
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

        private sealed class AcademicYearDtoResponse
        {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public int Level { get; set; }
        }
    }
}
