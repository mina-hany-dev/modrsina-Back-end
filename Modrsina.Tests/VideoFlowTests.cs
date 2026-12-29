using Microsoft.EntityFrameworkCore;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Implementation;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class VideoFlowTests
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

        [Fact]
        public async Task Upload_SavesTheVideoForTheCourse()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, teacher.Id);

            var result = await services.VideoService.UploadAsync(
                new FakeImageFile("lesson.mp4", "video/mp4"),
                course.Id);

            var saved = await db.Context.Vedio.SingleAsync();

            Assert.Equal("bunny-video-id", result.BunnyVideoId);
            Assert.Equal(saved.PublicId, result.PublicId);
            Assert.Equal(course.Id, saved.CourseId);
            Assert.Equal("lesson.mp4", saved.Title);
            Assert.Equal("bunny-video-id", saved.VideoId);
            Assert.Equal(0, saved.DurationInSeconds);
            Assert.Equal(0, saved.Order);
            Assert.Equal(0, saved.Views);
            Assert.True(saved.IsActive);
        }

        [Fact]
        public async Task Upload_AppendsTheVideoAfterTheExistingOnes()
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

            await services.VideoService.UploadAsync(
                new FakeImageFile("lesson-3.mp4", "video/mp4"),
                course.Id);

            var saved = await db.Context.Vedio
                .SingleAsync(x => x.VideoId == "bunny-video-id");

            Assert.Equal(2, saved.Order);
        }

        [Fact]
        public async Task Upload_RejectsCourseOfAnotherTeacher()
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
                services.VideoService.UploadAsync(
                    new FakeImageFile("lesson.mp4", "video/mp4"),
                    course.Id));

            Assert.Empty(await db.Context.Vedio.ToListAsync());
        }

        [Fact]
        public async Task Upload_RejectsUnknownCourse()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                services.VideoService.UploadAsync(
                    new FakeImageFile("lesson.mp4", "video/mp4"),
                    999));

            Assert.Empty(await db.Context.Vedio.ToListAsync());
        }

        [Fact]
        public async Task Upload_RejectsStudent()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.VideoService.UploadAsync(
                    new FakeImageFile("lesson.mp4", "video/mp4"),
                    course.Id));

            Assert.Empty(await db.Context.Vedio.ToListAsync());
        }

        [Fact]
        public async Task Upload_RejectsEmptyFile()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.VideoService.UploadAsync(
                    new FakeImageFile("lesson.mp4", "video/mp4", Array.Empty<byte>()),
                    course.Id));
        }

        [Fact]
        public async Task Upload_DoesNotSaveTheVideoWhenBunnyFails()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);
            var services = new TestServices(db, teacher.Id);

            var failing = new VideoService(
                new FakeBunnyStreamService(true),
                services.UploadToken,
                db.Vedios,
                db.Courses,
                db.CourseEnrollments,
                db.Users,
                services.Jwt,
                db.UnitOfWork);

            await Assert.ThrowsAsync<BadGatewayException>(() =>
                failing.UploadAsync(
                    new FakeImageFile("lesson.mp4", "video/mp4"),
                    course.Id));

            Assert.Empty(await db.Context.Vedio.ToListAsync());
        }

        [Fact]
        public async Task SyncDuration_SavesTheDurationFromBunny()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);

            var video = new Vedio("Lesson 1", "bunny-1", 0, 0, course.Id);

            await db.Context.Vedio.AddAsync(video);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var service = new VideoService(
                new FakeBunnyStreamService(duration: 754),
                services.UploadToken,
                db.Vedios,
                db.Courses,
                db.CourseEnrollments,
                db.Users,
                services.Jwt,
                db.UnitOfWork);

            var duration = await service.SyncDurationAsync(video.PublicId);

            var saved = await db.Context.Vedio.SingleAsync();

            Assert.Equal(754, duration);
            Assert.Equal(754, saved.DurationInSeconds);
            Assert.NotNull(saved.UpdatedAt);
        }

        [Fact]
        public async Task SyncDuration_KeepsTheStoredDurationWhenBunnyHasNone()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await AddCourseAsync(db, teacher.Id);

            var video = new Vedio("Lesson 1", "bunny-1", 0, 0, course.Id);

            await db.Context.Vedio.AddAsync(video);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var service = new VideoService(
                new FakeBunnyStreamService(duration: 0),
                services.UploadToken,
                db.Vedios,
                db.Courses,
                db.CourseEnrollments,
                db.Users,
                services.Jwt,
                db.UnitOfWork);

            var duration = await service.SyncDurationAsync(video.PublicId);

            var saved = await db.Context.Vedio.SingleAsync();

            Assert.Equal(0, duration);
            Assert.Equal(0, saved.DurationInSeconds);
            Assert.Null(saved.UpdatedAt);
        }

        [Fact]
        public async Task SyncDuration_RejectsCourseOfAnotherTeacher()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();
            var other = await db.AddTeacherAsync(
                firstName: "Hany",
                phone: "01000000009",
                email: "other@modrsina.test");
            var course = await AddCourseAsync(db, owner.Id);

            var video = new Vedio("Lesson 1", "bunny-1", 0, 0, course.Id);

            await db.Context.Vedio.AddAsync(video);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, other.Id);

            var service = new VideoService(
                new FakeBunnyStreamService(duration: 754),
                services.UploadToken,
                db.Vedios,
                db.Courses,
                db.CourseEnrollments,
                db.Users,
                services.Jwt,
                db.UnitOfWork);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                service.SyncDurationAsync(video.PublicId));
        }
    }
}
