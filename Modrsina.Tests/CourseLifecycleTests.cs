using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class CourseLifecycleTests
    {
        private static async Task<(Teacher teacher, Course course)> SeedAsync(
            TestDatabase db)
        {
            var teacher = await db.AddTeacherAsync();

            var course = Course.Create(
                "Math", "Primary math", teacher.Id, 100, Level.Primary);

            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            return (teacher, course);
        }

        [Fact]
        public async Task SetClosed_ClosesAndReopensTheCourse()
        {
            await using var db = new TestDatabase();
            var (teacher, course) = await SeedAsync(db);

            var services = new TestServices(db, teacher.Id);

            var closed = await services.CourseService
                .SetClosedAsync(course.PublicId, true);

            Assert.True(closed.Closed);

            var reopened = await services.CourseService
                .SetClosedAsync(course.PublicId, false);

            Assert.False(reopened.Closed);
        }

        [Fact]
        public async Task SetBlocked_IsAnAdminAction()
        {
            await using var db = new TestDatabase();
            var (teacher, course) = await SeedAsync(db);
            var admin = await db.AddAdminAsync();

            var teacherServices = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                teacherServices.CourseService.SetBlockedAsync(course.PublicId, true));

            var adminServices = new TestServices(db, admin.Id);

            var blocked = await adminServices.CourseService
                .SetBlockedAsync(course.PublicId, true);

            Assert.True(blocked.IsBlocked);
        }

        [Fact]
        public async Task SetImage_StoresTheCourseImage()
        {
            await using var db = new TestDatabase();
            var (teacher, course) = await SeedAsync(db);

            var services = new TestServices(db, teacher.Id);

            var updated = await services.CourseService.SetImageAsync(
                course.PublicId,
                new FakeImageFile("course.png", "image/png"));

            Assert.Equal("/courses/stored.png", updated.ImgPath);
        }

        [Fact]
        public async Task SetImage_RejectsAnotherTeacher()
        {
            await using var db = new TestDatabase();
            var (_, course) = await SeedAsync(db);
            var other = await db.AddTeacherAsync(
                "Hany", "Samir", "01000000009", "other@modrsina.test");

            var services = new TestServices(db, other.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.CourseService.SetImageAsync(
                    course.PublicId,
                    new FakeImageFile("course.png", "image/png")));
        }

        [Fact]
        public async Task GetStudents_ReturnsTheEnrolledStudentsAndCounts()
        {
            await using var db = new TestDatabase();
            var (teacher, course) = await SeedAsync(db);
            var student = await db.AddStudentAsync();

            await db.CourseEnrollments.AddAsync(
                CourseEnrollment.Create(course.Id, student.Id));
            await db.Vedios.AddAsync(
                new Vedio("Lesson 1", "bunny-1", 300, 0, course.Id));
            await db.Exams.AddAsync(new Exam("Quiz 1", 30, course.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var result = await services.CourseService.GetStudentsAsync(course.PublicId);

            Assert.Equal(1, result.CountOfStudents);
            Assert.Equal(1, result.CountOfVideos);
            Assert.Equal(1, result.CountOfExams);
            Assert.Equal("Sara Adel", Assert.Single(result.Students).Name);
        }
    }
}
