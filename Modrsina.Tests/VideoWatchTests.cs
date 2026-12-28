using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class VideoWatchTests
    {
        private static async Task<(Teacher teacher, Student student, Vedio video)> SetupAsync(
            TestDatabase db,
            bool enroll = true)
        {
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();

            var course = Course.Create(
                "Math", "Primary math", teacher.Id, 100, Level.Primary);

            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            if (enroll)
            {
                await db.CourseEnrollments.AddAsync(
                    CourseEnrollment.Create(course.Id, student.Id));
            }

            var video = new Vedio("Lesson 1", "bunny-video-1", 600, 1, course.Id);

            await db.Context.Vedio.AddAsync(video);
            await db.Context.SaveChangesAsync();

            return (teacher, student, video);
        }

        [Fact]
        public async Task Watch_ReturnsVideo_AndIncrementsViews()
        {
            await using var db = new TestDatabase();
            var (_, student, video) = await SetupAsync(db);
            var services = new TestServices(db, student.Id);

            var first = await services.VideoService.GetForStudentAsync(video.PublicId);
            var second = await services.VideoService.GetForStudentAsync(video.PublicId);

            Assert.Equal("Lesson 1", first.Title);
            Assert.Equal("bunny-video-1", first.VideoId);
            Assert.Equal(1, first.Views);
            Assert.Equal(2, second.Views);
        }

        [Fact]
        public async Task Watch_RejectsStudentThatIsNotEnrolled()
        {
            await using var db = new TestDatabase();
            var (_, student, video) = await SetupAsync(db, enroll: false);
            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.VideoService.GetForStudentAsync(video.PublicId));

            Assert.Equal(0, video.Views);
        }

        [Fact]
        public async Task Watch_RejectsInactiveVideo()
        {
            await using var db = new TestDatabase();
            var (_, student, video) = await SetupAsync(db);

            video.Deactivate();
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.VideoService.GetForStudentAsync(video.PublicId));
        }

        [Fact]
        public async Task Watch_RejectsUnknownVideo()
        {
            await using var db = new TestDatabase();
            var (_, student, _) = await SetupAsync(db);
            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                services.VideoService.GetForStudentAsync(Guid.NewGuid()));
        }

        [Fact]
        public async Task Watch_RejectsTeacher()
        {
            await using var db = new TestDatabase();
            var (teacher, _, video) = await SetupAsync(db);
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.VideoService.GetForStudentAsync(video.PublicId));
        }
    }
}
