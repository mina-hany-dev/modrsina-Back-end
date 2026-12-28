using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Modrsina.Tests
{
    public class SwaggerTests : IClassFixture<WebApplicationFactory<Modrsina.Program>>
    {
        private readonly WebApplicationFactory<Modrsina.Program> _factory;

        public SwaggerTests(WebApplicationFactory<Modrsina.Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task SwaggerDocument_Generates()
        {
            var client = _factory
                .WithWebHostBuilder(builder => builder.UseEnvironment("Development"))
                .CreateClient();

            var response = await client.GetAsync("/swagger/v1/swagger.json");

            var body = await response.Content.ReadAsStringAsync();

            Assert.True(
                response.StatusCode == HttpStatusCode.OK,
                $"Swagger returned {(int)response.StatusCode}: {body}");

            Assert.Contains("/Request", body);
            Assert.Contains("multipart/form-data", body);
        }
    }
}
