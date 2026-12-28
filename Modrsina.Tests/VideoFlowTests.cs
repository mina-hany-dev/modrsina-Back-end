using Modrsina.Application.Exceptions;
using Xunit;

namespace Modrsina.Tests
{
    public class VideoFlowTests
    {
        [Fact]
        public async Task Upload_ReturnsBunnyVideoId()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            var result = await services.VideoService.UploadAsync(
                new FakeImageFile("lesson.mp4", "video/mp4"));

            Assert.Equal("bunny-video-id", result.BunnyVideoId);
        }

        [Fact]
        public async Task Upload_RejectsEmptyFile()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.VideoService.UploadAsync(
                    new FakeImageFile("lesson.mp4", "video/mp4", Array.Empty<byte>())));
        }

        [Fact]
        public async Task Upload_MapsBunnyFailureToBadGateway()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            var failing = new Modrsina.Application.Implementation.VideoService(
                new FakeBunnyStreamService(true),
                db.Vedios,
                db.CourseEnrollments,
                db.Users,
                services.Jwt,
                db.UnitOfWork);

            await Assert.ThrowsAsync<BadGatewayException>(() =>
                failing.UploadAsync(new FakeImageFile("lesson.mp4", "video/mp4")));
        }
    }
}
