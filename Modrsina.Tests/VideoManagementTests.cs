using Modrsina.Application.DTOs;
using Modrsina.Application.Implementation;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class VideoManagementTests
    {
        private static async Task<Course> SeedCourseAsync(
            TestDatabase db,
            Teacher teacher)
        {
            var course = Course.Create(
                "Math", "Primary math", teacher.Id, 100, Level.Primary);

            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            return course;
        }

        private static async Task<Vedio> SeedVideoAsync(
            TestDatabase db,
            Course course,
            string title,
            int order)
        {
            var video = new Vedio(title, $"bunny-{order}", 120, order, course.Id);

            await db.Vedios.AddAsync(video);
            await db.Context.SaveChangesAsync();

            return video;
        }

        [Fact]
        public async Task GetCourseVideos_ReturnsThemInOrder()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            await SeedVideoAsync(db, course, "Lesson 2", 1);
            await SeedVideoAsync(db, course, "Lesson 1", 0);

            var services = new TestServices(db, teacher.Id);

            var videos = await services.VideoService.GetCourseVideosAsync(course.Id);

            Assert.Equal(2, videos.Count);
            Assert.Equal("Lesson 1", videos[0].Title);
            Assert.Equal("Lesson 2", videos[1].Title);
        }

        [Fact]
        public async Task GetCourseVideos_RejectsAnotherTeacher()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var other = await db.AddTeacherAsync(
                "Hany",
                "Samir",
                "01000000009",
                "other@modrsina.test");
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, other.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.VideoService.GetCourseVideosAsync(course.Id));
        }

        [Fact]
        public async Task Update_ChangesTitleAndDescription()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);
            var video = await SeedVideoAsync(db, course, "Lesson 1", 0);

            var services = new TestServices(db, teacher.Id);

            var updated = await services.VideoService.UpdateAsync(
                new UpdateVideoDto
                {
                    PublicId = video.PublicId,
                    Title = "Intro",
                    Description = "The first lesson"
                });

            Assert.Equal("Intro", updated.Title);
            Assert.Equal("The first lesson", updated.Description);
        }

        [Fact]
        public async Task Update_RejectsAnEmptyTitle()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);
            var video = await SeedVideoAsync(db, course, "Lesson 1", 0);

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.VideoService.UpdateAsync(new UpdateVideoDto
                {
                    PublicId = video.PublicId,
                    Title = " "
                }));
        }

        [Fact]
        public async Task Reorder_AssignsTheNewOrder()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            var first = await SeedVideoAsync(db, course, "Lesson 1", 0);
            var second = await SeedVideoAsync(db, course, "Lesson 2", 1);

            var services = new TestServices(db, teacher.Id);

            var videos = await services.VideoService.ReorderAsync(
                new ReorderVideosDto
                {
                    CourseId = course.Id,
                    PublicIds = new List<Guid> { second.PublicId, first.PublicId }
                });

            Assert.Equal("Lesson 2", videos[0].Title);
            Assert.Equal(0, videos[0].Order);
            Assert.Equal("Lesson 1", videos[1].Title);
            Assert.Equal(1, videos[1].Order);
        }

        [Fact]
        public async Task Reorder_RejectsAnIncompleteList()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            var first = await SeedVideoAsync(db, course, "Lesson 1", 0);
            await SeedVideoAsync(db, course, "Lesson 2", 1);

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.VideoService.ReorderAsync(new ReorderVideosDto
                {
                    CourseId = course.Id,
                    PublicIds = new List<Guid> { first.PublicId }
                }));
        }

        [Fact]
        public async Task SetActive_HidesTheVideoFromStudents()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            var course = await SeedCourseAsync(db, teacher);
            var video = await SeedVideoAsync(db, course, "Lesson 1", 0);

            await db.CourseEnrollments.AddAsync(
                CourseEnrollment.Create(course.Id, student.Id));
            await db.Context.SaveChangesAsync();

            var teacherServices = new TestServices(db, teacher.Id);

            var hidden = await teacherServices.VideoService.SetActiveAsync(
                new SetVideoActiveDto
                {
                    PublicId = video.PublicId,
                    IsActive = false
                });

            Assert.False(hidden.IsActive);

            var studentServices = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                studentServices.VideoService.GetForStudentAsync(video.PublicId));
        }

        [Fact]
        public async Task Delete_RemovesTheVideo()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);
            var video = await SeedVideoAsync(db, course, "Lesson 1", 0);

            var services = new TestServices(db, teacher.Id);

            await services.VideoService.DeleteAsync(video.PublicId);

            Assert.Empty(db.Context.Vedio);
        }

        [Fact]
        public async Task SyncDuration_StoresTheBunnyDuration()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);
            var video = await SeedVideoAsync(db, course, "Lesson 1", 0);

            var services = new TestServices(db, teacher.Id);

            var videoService = new VideoService(
                new FakeBunnyStreamService(duration: 420),
                services.UploadToken,
                db.Vedios,
                db.Courses,
                db.CourseEnrollments,
                db.Users,
                services.Jwt,
                db.UnitOfWork);

            var duration = await videoService.SyncDurationAsync(video.PublicId);

            Assert.Equal(420, duration);
            Assert.Equal(420, video.DurationInSeconds);
        }

        [Fact]
        public async Task CompleteUpload_StoresTheDuration()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, teacher.Id);

            var videoService = new VideoService(
                new FakeBunnyStreamService(duration: 555),
                services.UploadToken,
                db.Vedios,
                db.Courses,
                db.CourseEnrollments,
                db.Users,
                services.Jwt,
                db.UnitOfWork);

            var token = services.UploadToken.Create(new UploadTicket
            {
                CourseId = course.Id,
                TeacherId = teacher.Id,
                VideoId = "bunny-1",
                Title = "Lesson 1",
                ExpiresAt = DateTimeOffset.UtcNow.AddHours(1)
            });

            var result = await videoService.CompleteUploadAsync(
                new CompleteVideoUploadDto
                {
                    UploadToken = token,
                    Description = "The first lesson"
                });

            var video = await db.Vedios.GetByPublicIdAsync(result.PublicId);

            Assert.NotNull(video);
            Assert.Equal(555, video!.DurationInSeconds);
        }
    }
}
