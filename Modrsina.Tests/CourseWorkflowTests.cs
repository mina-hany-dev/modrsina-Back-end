using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class CourseWorkflowTests
    {
        private static async Task<(Teacher teacher, Course course)> SetupAsync(
            TestDatabase db)
        {
            var teacher = await db.AddTeacherAsync();

            await db.TeacherLevels.AddAsync(
                new TeacherLevels(Level.Primary, teacher.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var created = await services.CourseService.AddCourseAsync(new AddCourseDto
            {
                Title = "Math",
                Description = "Primary math",
                price = 100
            });

            var courseId = await db.Courses.GetCourseIdByPublicIdAsync(created.PublicId);
            var course = await db.Courses.GetCourseByIdAsync(courseId!.Value);

            return (teacher, course!);
        }

        [Fact]
        public async Task UpdateCourse_ChangesDetails_ForOwner()
        {
            await using var db = new TestDatabase();
            var (teacher, course) = await SetupAsync(db);
            var services = new TestServices(db, teacher.Id);

            var result = await services.CourseService.UpdateAsync(new UpdateCourseDto
            {
                PublicId = course.PublicId,
                Title = "Math 2",
                Description = "Second term",
                price = 150
            });

            Assert.Equal("Math 2", result.Title);
            Assert.Equal(150, result.price);

            var stored = await db.Courses.GetCourseByIdAsync(course.Id);
            Assert.Equal("Second term", stored!.Description);
        }

        [Fact]
        public async Task UpdateCourse_RejectsOtherTeacher()
        {
            await using var db = new TestDatabase();
            var (_, course) = await SetupAsync(db);
            var other = await db.AddTeacherAsync(
                "Hany", "Samir", "01000000009", "other@modrsina.test");
            var services = new TestServices(db, other.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.CourseService.UpdateAsync(new UpdateCourseDto
                {
                    PublicId = course.PublicId,
                    Title = "Hijacked",
                    Description = "Not mine",
                    price = 1
                }));
        }

        [Fact]
        public async Task DeleteCourse_RemovesCourseAndDecrementsLevelCount()
        {
            await using var db = new TestDatabase();
            var (teacher, course) = await SetupAsync(db);
            var services = new TestServices(db, teacher.Id);

            await services.CourseService.DeleteAsync(course.PublicId);

            Assert.Null(await db.Courses.GetCourseByIdAsync(course.Id));

            var level = await db.TeacherLevels
                .GetByTeacherIdAndLevelAsync(teacher.Id, Level.Primary);

            Assert.Equal(0, level!.CountOfCourses);
        }

        [Fact]
        public async Task DeleteCourse_RefusesWhenCourseHasExams()
        {
            await using var db = new TestDatabase();
            var (teacher, course) = await SetupAsync(db);

            await db.Exams.AddAsync(new Exam("Quiz 1", 30, course.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.CourseService.DeleteAsync(course.PublicId));

            Assert.NotNull(await db.Courses.GetCourseByIdAsync(course.Id));
        }

        [Fact]
        public async Task DeleteCourse_RejectsOtherTeacher()
        {
            await using var db = new TestDatabase();
            var (_, course) = await SetupAsync(db);
            var other = await db.AddTeacherAsync(
                "Hany", "Samir", "01000000009", "other@modrsina.test");
            var services = new TestServices(db, other.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.CourseService.DeleteAsync(course.PublicId));
        }

        [Fact]
        public async Task GetEnrolledCourses_ReturnsOnlyEnrolled()
        {
            await using var db = new TestDatabase();
            var (_, course) = await SetupAsync(db);
            var student = await db.AddStudentAsync();

            await db.CourseEnrollments.AddAsync(
                CourseEnrollment.Create(course.Id, student.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, student.Id);

            var courses = await services.CourseService.GetEnrolledCoursesAsync();

            Assert.Equal(course.PublicId, Assert.Single(courses).PublicId);
        }
    }
}
