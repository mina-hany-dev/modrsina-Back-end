using Microsoft.Extensions.Configuration;
using Modrsina.Application.Interface;
using Modrsina.Infrastructure.ServiceImplementation;
using Xunit;

namespace Modrsina.Tests
{
    public class UploadTokenTests
    {
        private static UploadTokenService CreateService(
            string secretKey = "test-secret-key-for-video-uploads")
        {
            return new UploadTokenService(
                new ConfigurationBuilder()
                    .AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        ["JwtSettings:SecretKey"] = secretKey
                    })
                    .Build());
        }

        private static UploadTicket CreateTicket(
            DateTimeOffset? expiresAt = null)
        {
            return new UploadTicket
            {
                CourseId = 12,
                TeacherId = 34,
                VideoId = "8a4d2f0e-9c31-4c55-9b1e-0d6f1f2b3c4d",
                Title = "المحاضرة الأولى lesson.mp4",
                ExpiresAt = expiresAt
                    ?? DateTimeOffset.UtcNow.AddHours(24)
            };
        }

        [Fact]
        public void Create_ThenRead_ReturnsTheSameTicket()
        {
            var service = CreateService();

            var token = service.Create(CreateTicket());

            var ticket = service.Read(token);

            Assert.NotNull(ticket);
            Assert.Equal(12, ticket!.CourseId);
            Assert.Equal(34, ticket.TeacherId);
            Assert.Equal(
                "8a4d2f0e-9c31-4c55-9b1e-0d6f1f2b3c4d",
                ticket.VideoId);
            Assert.Equal("المحاضرة الأولى lesson.mp4", ticket.Title);
        }

        [Fact]
        public void Read_RejectsTamperedToken()
        {
            var service = CreateService();

            var token = service.Create(CreateTicket());
            var tampered = token[..^1] + (token[^1] == 'A' ? 'B' : 'A');

            Assert.Null(service.Read(tampered));
        }

        [Fact]
        public void Read_RejectsTokenSignedWithAnotherKey()
        {
            var token = CreateService("another-secret-key-for-video-uploads")
                .Create(CreateTicket());

            Assert.Null(CreateService().Read(token));
        }

        [Fact]
        public void Read_RejectsExpiredToken()
        {
            var service = CreateService();

            var token = service.Create(
                CreateTicket(DateTimeOffset.UtcNow.AddMinutes(-1)));

            Assert.Null(service.Read(token));
        }

        [Fact]
        public void Read_RejectsGarbage()
        {
            var service = CreateService();

            Assert.Null(service.Read(string.Empty));
            Assert.Null(service.Read("abc"));
            Assert.Null(service.Read("a.b.c"));
        }
    }
}
