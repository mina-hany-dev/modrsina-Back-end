using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class CourseDetailsTests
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

        [Fact]
        public async Task CreateCourse_ReturnsTheInternalId()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.TeacherLevels.AddAsync(
                new TeacherLevels(Level.Primary, teacher.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var created = await services.CourseService.AddCourseAsync(
                new AddCourseDto
                {
                    Title = "Math",
                    Description = "Primary math",
                    price = 100
                });

            Assert.True(created.Id > 0);
        }

        [Fact]
        public async Task GetCourseDetails_ReturnsVideosAndExamsForTheOwner()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            await db.Vedios.AddAsync(
                new Vedio("Lesson 1", "bunny-1", 300, 0, course.Id));
            await db.Vedios.AddAsync(
                new Vedio("Lesson 2", "bunny-2", 200, 1, course.Id));
            await db.Exams.AddAsync(new Exam("Quiz 1", 30, course.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var details = await services.CourseService
                .GetCourseDetailsAsync(course.PublicId);

            Assert.Equal(course.Id, details.Id);
            Assert.Equal("Math", details.Title);
            Assert.Equal(2, details.Videos.Count);
            Assert.Equal("Lesson 1", details.Videos[0].Title);
            Assert.Equal(300, details.Videos[0].DurationInSeconds);
            Assert.Equal("Quiz 1", Assert.Single(details.Exams).Title);
        }

        [Fact]
        public async Task GetCourseDetails_HidesInactiveContentFromTheStudent()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            var course = await SeedCourseAsync(db, teacher);

            await db.CourseEnrollments.AddAsync(
                CourseEnrollment.Create(course.Id, student.Id));

            await db.Vedios.AddAsync(
                new Vedio("Lesson 1", "bunny-1", 300, 0, course.Id));

            var hidden = new Vedio("Lesson 2", "bunny-2", 200, 1, course.Id);
            hidden.Deactivate();

            await db.Vedios.AddAsync(hidden);
            await db.Exams.AddAsync(new Exam("Quiz 1", 30, course.Id));

            var closed = new Exam("Quiz 2", 30, course.Id);
            closed.Deactivate();

            await db.Exams.AddAsync(closed);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, student.Id);

            var details = await services.CourseService
                .GetCourseDetailsAsync(course.PublicId);

            Assert.Equal("Lesson 1", Assert.Single(details.Videos).Title);
            Assert.Equal("Quiz 1", Assert.Single(details.Exams).Title);
        }

        [Fact]
        public async Task GetCourseDetails_RejectsAStudentThatIsNotEnrolled()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.CourseService.GetCourseDetailsAsync(course.PublicId));
        }

        [Fact]
        public async Task GetCourseDetails_RejectsAnotherTeacher()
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
                services.CourseService.GetCourseDetailsAsync(course.PublicId));
        }

        [Fact]
        public async Task GetCourseDetails_RejectsAnUnknownCourse()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                services.CourseService.GetCourseDetailsAsync(Guid.NewGuid()));
        }
    }
}
