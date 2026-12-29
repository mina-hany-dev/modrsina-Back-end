using Microsoft.EntityFrameworkCore;
using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Implementation;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class VideoUploadSessionTests
    {
        private static async Task<Course> AddCourseAsync(
            TestDatabase db,
            int teacherId)
        {
            var course = Course.Create(
                "Math", "Primary math", teacherId, 100, Level.Primary);

            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            return course;
        }

        private static Task<VideoUploadSessionDto> StartUploadAsync(
            TestServices services,
            int courseId,
            string fileName = "lesson.mp4")
        {
            return services.VideoService.CreateUploadSessionAsync(
                new CreateVideoUploadDto
                {
                    CourseId = courseId,
                    FileName = fileName
                });
        }

        [Fact]
        public async Task Session_ReturnsTusCredentialsForOwnedCourse()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, teacher.Id);

            var session = await StartUploadAsync(services, course.Id);

            Assert.Equal("bunny-video-id", session.VideoId);
            Assert.Equal("library-id", session.LibraryId);
            Assert.Equal("signature", session.Signature);
            Assert.Equal(
                "https://video.bunnycdn.com/tusupload",
                session.TusEndpoint);
            Assert.Equal("lesson.mp4", session.Title);
            Assert.False(string.IsNullOrWhiteSpace(session.UploadToken));
            Assert.True(
                session.ExpireAt > DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            Assert.Empty(await db.Context.Vedio.ToListAsync());
        }

        [Fact]
        public async Task Session_RejectsCourseOfAnotherTeacher()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();
            var other = await db.AddTeacherAsync(
                firstName: "Hany",
                phone: "01000000009",
                email: "other@modrsina.test");
            var course = await AddCourseAsync(db, owner.Id);
            var services = new TestServices(db, other.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                StartUploadAsync(services, course.Id));
        }

        [Fact]
        public async Task Session_RejectsUnknownCourse()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                StartUploadAsync(services, 999));
        }

        [Fact]
        public async Task Session_RejectsStudent()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                StartUploadAsync(services, course.Id));
        }

        [Fact]
        public async Task Session_RejectsEmptyFileName()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                StartUploadAsync(services, course.Id, "  "));
        }

        [Fact]
        public async Task Complete_SavesTheVideoForTheCourse()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, teacher.Id);

            var session = await StartUploadAsync(services, course.Id);

            var result = await services.VideoService.CompleteUploadAsync(
                new CompleteVideoUploadDto
                {
                    UploadToken = session.UploadToken,
                    Description = "First lesson"
                });

            var saved = await db.Context.Vedio.SingleAsync();

            Assert.Equal("bunny-video-id", result.BunnyVideoId);
            Assert.Equal(saved.PublicId, result.PublicId);
            Assert.Equal(course.Id, saved.CourseId);
            Assert.Equal("lesson.mp4", saved.Title);
            Assert.Equal("First lesson", saved.Description);
            Assert.Equal("bunny-video-id", saved.VideoId);
            Assert.Equal(0, saved.DurationInSeconds);
            Assert.Equal(0, saved.Order);
            Assert.True(saved.IsActive);
        }

        [Fact]
        public async Task Complete_AppendsTheVideoAfterTheExistingOnes()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);

            await db.Context.Vedio.AddAsync(
                new Vedio("Lesson 1", "bunny-1", 600, 0, course.Id));
            await db.Context.Vedio.AddAsync(
                new Vedio("Lesson 2", "bunny-2", 600, 1, course.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var session = await StartUploadAsync(services, course.Id);

            await services.VideoService.CompleteUploadAsync(
                new CompleteVideoUploadDto { UploadToken = session.UploadToken });

            var saved = await db.Context.Vedio
                .SingleAsync(x => x.VideoId == "bunny-video-id");

            Assert.Equal(2, saved.Order);
        }

        [Fact]
        public async Task Complete_SavesOnlyOneRowWhenCalledTwice()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, teacher.Id);

            var session = await StartUploadAsync(services, course.Id);

            var dto = new CompleteVideoUploadDto
            {
                UploadToken = session.UploadToken
            };

            var first = await services.VideoService.CompleteUploadAsync(dto);
            var second = await services.VideoService.CompleteUploadAsync(dto);

            Assert.Equal(first.PublicId, second.PublicId);
            Assert.Single(await db.Context.Vedio.ToListAsync());
        }

        [Fact]
        public async Task Complete_RejectsTokenOfAnotherTeacher()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();
            var other = await db.AddTeacherAsync(
                firstName: "Hany",
                phone: "01000000009",
                email: "other@modrsina.test");
            var course = await AddCourseAsync(db, owner.Id);

            var ownerServices = new TestServices(db, owner.Id);
            var otherServices = new TestServices(db, other.Id);

            var session = await StartUploadAsync(ownerServices, course.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                otherServices.VideoService.CompleteUploadAsync(
                    new CompleteVideoUploadDto
                    {
                        UploadToken = session.UploadToken
                    }));

            Assert.Empty(await db.Context.Vedio.ToListAsync());
        }

        [Fact]
        public async Task Complete_RejectsUnknownToken()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.VideoService.CompleteUploadAsync(
                    new CompleteVideoUploadDto
                    {
                        UploadToken = "not-a-real-token"
                    }));

            Assert.Empty(await db.Context.Vedio.ToListAsync());
        }

        [Fact]
        public async Task Complete_RejectsWhenBunnyHasNoUpload()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, teacher.Id);

            var service = new VideoService(
                new FakeBunnyStreamService(status: 0),
                services.UploadToken,
                db.Vedios,
                db.Courses,
                db.CourseEnrollments,
                db.Users,
                services.Jwt,
                db.UnitOfWork);

            var session = await service.CreateUploadSessionAsync(
                new CreateVideoUploadDto
                {
                    CourseId = course.Id,
                    FileName = "lesson.mp4"
                });

            await Assert.ThrowsAsync<BadRequestException>(() =>
                service.CompleteUploadAsync(
                    new CompleteVideoUploadDto
                    {
                        UploadToken = session.UploadToken
                    }));

            Assert.Empty(await db.Context.Vedio.ToListAsync());
        }
    }
}
