using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Modrsina.Tests
{
    public class VideoUploadEndpointTests
        : IClassFixture<WebApplicationFactory<Modrsina.Program>>
    {
        private readonly WebApplicationFactory<Modrsina.Program> _factory;

        public VideoUploadEndpointTests(
            WebApplicationFactory<Modrsina.Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task UploadEndpoints_AreDocumented()
        {
            var client = _factory
                .WithWebHostBuilder(builder => builder.UseEnvironment("Development"))
                .CreateClient();

            var response = await client.GetAsync("/swagger/v1/swagger.json");

            var body = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("/Videos/upload-session", body);
            Assert.Contains("/Videos/upload-complete", body);
        }

        [Fact]
        public async Task UploadSession_RequiresATeacherToken()
        {
            var client = _factory.CreateClient();

            var response = await client.PostAsJsonAsync(
                "/api/Videos/upload-session",
                new { courseId = 1, fileName = "lesson.mp4" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task UploadComplete_RequiresATeacherToken()
        {
            var client = _factory.CreateClient();

            var response = await client.PostAsJsonAsync(
                "/api/Videos/upload-complete",
                new { uploadToken = "token" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
