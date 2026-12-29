using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class CourseFlowTests
    {
        [Fact]
        public async Task AddCourse_IncrementsTeacherLevelCourseCount()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Primary, teacher.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            var created = await services.CourseService.AddCourseAsync(new AddCourseDto
            {
                Title = "Math",
                Description = "Primary math",
                price = 100
            });

            Assert.NotNull(created);
            Assert.NotEqual(Guid.Empty, created.PublicId);

            var levels = await db.TeacherLevels.GetLevlesByTeacherId(teacher.Id);
            Assert.Equal(1, Assert.Single(levels).CountOfCourses);

            var courseId = await db.Courses.GetCourseIdByPublicIdAsync(created.PublicId);
            var course = await db.Courses.GetCourseByIdAsync(courseId!.Value);
            Assert.Equal(Level.Primary, course!.Level);
        }

        [Fact]
        public async Task AddCourse_UsesGivenLevel_WhenTeacherHasTwoLevels()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Primary, teacher.Id));
            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Secondary, teacher.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await services.CourseService.AddCourseAsync(new AddCourseDto
            {
                Title = "Physics",
                Description = "Secondary physics",
                price = 200,
                Level = Level.Secondary
            });

            var primary = await db.TeacherLevels.GetByTeacherIdAndLevelAsync(teacher.Id, Level.Primary);
            var secondary = await db.TeacherLevels.GetByTeacherIdAndLevelAsync(teacher.Id, Level.Secondary);

            Assert.Equal(0, primary!.CountOfCourses);
            Assert.Equal(1, secondary!.CountOfCourses);
        }

        [Fact]
        public async Task AddCourse_RequiresLevel_WhenTeacherHasTwoLevels()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Primary, teacher.Id));
            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Secondary, teacher.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.CourseService.AddCourseAsync(new AddCourseDto
                {
                    Title = "Physics",
                    Description = "Secondary physics",
                    price = 200
                }));
        }

        [Fact]
        public async Task AddCourse_RejectsLevelTheTeacherDoesNotTeach()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Primary, teacher.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.CourseService.AddCourseAsync(new AddCourseDto
                {
                    Title = "Physics",
                    Description = "Secondary physics",
                    price = 200,
                    Level = Level.Secondary
                }));
        }

        [Fact]
        public async Task GetMyCourses_ReturnsOnlyOwnCourses()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var other = await db.AddTeacherAsync(
                "Hany",
                "Samir",
                "01000000009",
                "other@modrsina.test");

            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Primary, teacher.Id));
            await db.TeacherLevels.AddAsync(new TeacherLevels(Level.Primary, other.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, teacher.Id);
            var otherServices = new TestServices(db, other.Id);

            await services.CourseService.AddCourseAsync(new AddCourseDto
            {
                Title = "Mine",
                Description = "My course",
                price = 10
            });

            await otherServices.CourseService.AddCourseAsync(new AddCourseDto
            {
                Title = "Theirs",
                Description = "Their course",
                price = 10
            });

            var courses = await services.CourseService.GetMyCoursesAsync();

            Assert.Equal("Mine", Assert.Single(courses).Title);
        }
    }
}
