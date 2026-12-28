using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class CoursePurchaseTests
    {
        private static CreateCoursePurchaseDto Request(
            Course course,
            bool withScreenshot = true)
        {
            return new CreateCoursePurchaseDto
            {
                CoursePublicId = course.PublicId,
                PriceImg = withScreenshot
                    ? new FakeImageFile("receipt.png", "image/png")
                    : null
            };
        }

        private static async Task<(Teacher teacher, Student student, Course course)> SetupAsync(
            TestDatabase db)
        {
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();

            var course = Course.Create(
                "Math", "Primary math", teacher.Id, 250, Level.Primary);

            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            return (teacher, student, course);
        }

        [Fact]
        public async Task Create_StoresPendingCourseRequest()
        {
            await using var db = new TestDatabase();
            var (_, student, course) = await SetupAsync(db);
            var services = new TestServices(db, student.Id);

            var result = await services.PurchaseRequestService
                .CreateCourseRequestAsync(Request(course));

            Assert.Equal(RequestsTypes.BuyCourse, result.RequestsType);
            Assert.Equal(course.Id, result.TargetId);
            Assert.Equal(250, result.Price);
            Assert.Equal(State.pending, result.State);
            Assert.StartsWith("/payments/", result.PriceImg);
            Assert.Single(db.Context.Requests);
        }

        [Fact]
        public async Task Create_RejectsMissingScreenshot()
        {
            await using var db = new TestDatabase();
            var (_, student, course) = await SetupAsync(db);
            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.PurchaseRequestService
                    .CreateCourseRequestAsync(Request(course, false)));
        }

        [Fact]
        public async Task Create_RejectsAlreadyEnrolledStudent()
        {
            await using var db = new TestDatabase();
            var (_, student, course) = await SetupAsync(db);

            await db.CourseEnrollments.AddAsync(
                CourseEnrollment.Create(course.Id, student.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<ConflictException>(() =>
                services.PurchaseRequestService
                    .CreateCourseRequestAsync(Request(course)));
        }

        [Fact]
        public async Task Create_RejectsTeacher()
        {
            await using var db = new TestDatabase();
            var (teacher, _, course) = await SetupAsync(db);
            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.PurchaseRequestService
                    .CreateCourseRequestAsync(Request(course)));
        }

        [Fact]
        public async Task Approve_EnrollsStudent()
        {
            await using var db = new TestDatabase();
            var (_, student, course) = await SetupAsync(db);
            var admin = await db.AddAdminAsync();

            var studentServices = new TestServices(db, student.Id);
            var request = await studentServices.PurchaseRequestService
                .CreateCourseRequestAsync(Request(course));

            var adminServices = new TestServices(db, admin.Id);
            var approved = await adminServices.PurchaseRequestService
                .ApproveAsync(request.Id);

            Assert.Equal(State.Approved, approved.State);
            Assert.True(await db.CourseEnrollments.ExistsAsync(course.Id, student.Id));

            var enrolled = await studentServices.CourseService.GetEnrolledCoursesAsync();
            Assert.Equal(course.PublicId, Assert.Single(enrolled).PublicId);
        }

        [Fact]
        public async Task Reject_DoesNotEnroll_AndCannotBeApprovedAfter()
        {
            await using var db = new TestDatabase();
            var (_, student, course) = await SetupAsync(db);
            var admin = await db.AddAdminAsync();

            var studentServices = new TestServices(db, student.Id);
            var request = await studentServices.PurchaseRequestService
                .CreateCourseRequestAsync(Request(course));

            var adminServices = new TestServices(db, admin.Id);
            var rejected = await adminServices.PurchaseRequestService
                .RejectAsync(request.Id);

            Assert.Equal(State.NotApprove, rejected.State);
            Assert.False(await db.CourseEnrollments.ExistsAsync(course.Id, student.Id));

            await Assert.ThrowsAsync<BadRequestException>(() =>
                adminServices.PurchaseRequestService.ApproveAsync(request.Id));
        }

        [Fact]
        public async Task Pending_ListsCourseRequests()
        {
            await using var db = new TestDatabase();
            var (_, student, course) = await SetupAsync(db);
            var admin = await db.AddAdminAsync();

            var studentServices = new TestServices(db, student.Id);
            await studentServices.PurchaseRequestService
                .CreateCourseRequestAsync(Request(course));

            var adminServices = new TestServices(db, admin.Id);
            var pending = await adminServices.PurchaseRequestService.GetPendingAsync();

            var item = Assert.Single(pending);
            Assert.Equal("Math", item.Title);
            Assert.Equal(RequestsTypes.BuyCourse, item.RequestsType);
        }
    }
}
