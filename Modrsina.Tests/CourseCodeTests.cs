using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class CourseCodeTests
    {
        private static async Task<(Teacher teacher, Student student, Course course)> SetupAsync(
            TestDatabase db)
        {
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();

            var course = Course.Create(
                "Math", "Primary math", teacher.Id, 100, Level.Primary);

            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            return (teacher, student, course);
        }

        [Fact]
        public async Task CreateCodes_CreatesActiveCodes_ForOwner()
        {
            await using var db = new TestDatabase();
            var (teacher, _, course) = await SetupAsync(db);
            var services = new TestServices(db, teacher.Id);

            var codes = await services.CodeCourseService.CreateAsync(
                new CreateCourseCodesDto
                {
                    CoursePublicId = course.PublicId,
                    Count = 3
                });

            Assert.Equal(3, codes.Count);
            Assert.All(codes, x => Assert.True(x.IsActive));
            Assert.All(codes, x => Assert.False(x.Used));
            Assert.Equal(3, codes.Select(x => x.Code).Distinct().Count());
            Assert.Equal(3, db.Context.CourseCodes.Count());
        }

        [Fact]
        public async Task CreateCodes_RejectsOtherTeacher()
        {
            await using var db = new TestDatabase();
            var (_, _, course) = await SetupAsync(db);
            var other = await db.AddTeacherAsync(
                "Hany", "Samir", "01000000009", "other@modrsina.test");
            var services = new TestServices(db, other.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.CodeCourseService.CreateAsync(new CreateCourseCodesDto
                {
                    CoursePublicId = course.PublicId,
                    Count = 1
                }));
        }

        [Fact]
        public async Task CreateCodes_RejectsCountAboveLimit()
        {
            await using var db = new TestDatabase();
            var (teacher, _, course) = await SetupAsync(db);
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.CodeCourseService.CreateAsync(new CreateCourseCodesDto
                {
                    CoursePublicId = course.PublicId,
                    Count = 101
                }));
        }

        [Fact]
        public async Task GetCodes_ReturnsCodesOfTheCourse()
        {
            await using var db = new TestDatabase();
            var (teacher, _, course) = await SetupAsync(db);
            var services = new TestServices(db, teacher.Id);

            await services.CodeCourseService.CreateAsync(new CreateCourseCodesDto
            {
                CoursePublicId = course.PublicId,
                Count = 2
            });

            var codes = await services.CodeCourseService
                .GetByCourseAsync(course.PublicId);

            Assert.Equal(2, codes.Count);
        }

        [Fact]
        public async Task Redeem_EnrollsStudent_AndMarksCodeUsed()
        {
            await using var db = new TestDatabase();
            var (teacher, student, course) = await SetupAsync(db);

            var teacherServices = new TestServices(db, teacher.Id);
            var code = (await teacherServices.CodeCourseService.CreateAsync(
                new CreateCourseCodesDto
                {
                    CoursePublicId = course.PublicId,
                    Count = 1
                })).Single();

            var studentServices = new TestServices(db, student.Id);

            var redeemed = await studentServices.CodeCourseService
                .RedeemAsync(code.Code);

            Assert.True(redeemed.Used);
            Assert.NotNull(redeemed.UsedAt);
            Assert.True(await db.CourseEnrollments.ExistsAsync(course.Id, student.Id));

            var enrolled = await studentServices.CourseService.GetEnrolledCoursesAsync();
            Assert.Equal(course.PublicId, Assert.Single(enrolled).PublicId);
        }

        [Fact]
        public async Task Redeem_RejectsUsedCode()
        {
            await using var db = new TestDatabase();
            var (teacher, student, course) = await SetupAsync(db);
            var otherStudent = await db.AddStudentAsync(
                "Other", "Student", "01000000011", "other-student@modrsina.test");

            var teacherServices = new TestServices(db, teacher.Id);
            var code = (await teacherServices.CodeCourseService.CreateAsync(
                new CreateCourseCodesDto
                {
                    CoursePublicId = course.PublicId,
                    Count = 1
                })).Single();

            await new TestServices(db, student.Id).CodeCourseService
                .RedeemAsync(code.Code);

            var otherServices = new TestServices(db, otherStudent.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                otherServices.CodeCourseService.RedeemAsync(code.Code));
        }

        [Fact]
        public async Task Redeem_RejectsDeactivatedCode()
        {
            await using var db = new TestDatabase();
            var (teacher, student, course) = await SetupAsync(db);

            var teacherServices = new TestServices(db, teacher.Id);
            var code = (await teacherServices.CodeCourseService.CreateAsync(
                new CreateCourseCodesDto
                {
                    CoursePublicId = course.PublicId,
                    Count = 1
                })).Single();

            var deactivated = await teacherServices.CodeCourseService
                .DeactivateAsync(code.Id);

            Assert.False(deactivated.IsActive);

            var studentServices = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                studentServices.CodeCourseService.RedeemAsync(code.Code));
        }

        [Fact]
        public async Task Redeem_RejectsTeacher()
        {
            await using var db = new TestDatabase();
            var (teacher, _, course) = await SetupAsync(db);

            var services = new TestServices(db, teacher.Id);
            var code = (await services.CodeCourseService.CreateAsync(
                new CreateCourseCodesDto
                {
                    CoursePublicId = course.PublicId,
                    Count = 1
                })).Single();

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.CodeCourseService.RedeemAsync(code.Code));
        }

        [Fact]
        public async Task Deactivate_RejectsOtherTeacher()
        {
            await using var db = new TestDatabase();
            var (teacher, _, course) = await SetupAsync(db);
            var other = await db.AddTeacherAsync(
                "Hany", "Samir", "01000000009", "other@modrsina.test");

            var teacherServices = new TestServices(db, teacher.Id);
            var code = (await teacherServices.CodeCourseService.CreateAsync(
                new CreateCourseCodesDto
                {
                    CoursePublicId = course.PublicId,
                    Count = 1
                })).Single();

            var otherServices = new TestServices(db, other.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                otherServices.CodeCourseService.DeactivateAsync(code.Id));
        }
    }
}
