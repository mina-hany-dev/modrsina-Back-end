using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class ExamManagementTests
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

        private static QuestionRequest QuestionRequestFor(int examId)
        {
            var request = new QuestionRequest { examId = examId };

            var mcq = new AddQuestionDto
            {
                Title = "What is 2 + 2?",
                QuestionExplain = "Simple addition",
                QuestionDegree = 5,
                QuestionType = QuestionType.MCQ
            };

            mcq.Options.Add(new QuestionOptionDto { Text = "3" });
            mcq.Options.Add(new QuestionOptionDto { Text = "4", IsCorrect = true });

            request.addQuestionDtos.Add(mcq);

            request.addQuestionDtos.Add(new AddQuestionDto
            {
                Title = "The earth is flat.",
                QuestionExplain = "True or false",
                QuestionDegree = 3,
                QuestionType = QuestionType.TF,
                CorrectAnswer = false
            });

            return request;
        }

        [Fact]
        public async Task AddExam_ReturnsTheExamWithItsId()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, teacher.Id);

            var created = await services.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                Description = "First quiz",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            Assert.True(created.Id > 0);
            Assert.Equal(course.Id, created.CourseId);
            Assert.Equal("Quiz 1", created.Title);
            Assert.True(created.IsActive);
        }

        [Fact]
        public async Task AddQuestion_ComputesTotalMarks()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, teacher.Id);

            var created = await services.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            await services.ExamService.AddQuestionToExam(
                QuestionRequestFor(created.Id));

            var exam = Assert.Single(db.Context.Exam);

            Assert.Equal(8, exam.TotalMarks);
        }

        [Fact]
        public async Task GetCourseExams_ReturnsTheTeacherExams()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, teacher.Id);

            await services.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            var exams = await services.ExamService
                .GetCourseExamsAsync(course.PublicId);

            Assert.Equal("Quiz 1", Assert.Single(exams).Title);
        }

        [Fact]
        public async Task GetCourseExams_RejectsAnotherTeacher()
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
                services.ExamService.GetCourseExamsAsync(course.PublicId));
        }

        [Fact]
        public async Task GetExamDetails_ReturnsTheQuestions()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, teacher.Id);

            var created = await services.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            await services.ExamService.AddQuestionToExam(
                QuestionRequestFor(created.Id));

            var details = await services.ExamService
                .GetExamDetailsAsync(created.PublicId);

            Assert.Equal("Quiz 1", details.Exam.Title);
            Assert.Equal(2, details.Questions.Count);
        }

        [Fact]
        public async Task Update_ChangesTitleAndDuration()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, teacher.Id);

            var created = await services.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            var updated = await services.ExamService.UpdateAsync(
                new UpdateExamDto
                {
                    PublicId = created.PublicId,
                    Title = "Quiz 1 retake",
                    Description = "Longer",
                    DurationInMinutes = 45
                });

            Assert.Equal("Quiz 1 retake", updated.Title);
            Assert.Equal(45, updated.DurationInMinutes);
        }

        [Fact]
        public async Task SetActive_ClosesTheExamForStudents()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            var course = await SeedCourseAsync(db, teacher);

            await db.CourseEnrollments.AddAsync(
                CourseEnrollment.Create(course.Id, student.Id));
            await db.Context.SaveChangesAsync();

            var teacherServices = new TestServices(db, teacher.Id);

            var created = await teacherServices.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            var closed = await teacherServices.ExamService.SetActiveAsync(
                new SetExamActiveDto
                {
                    PublicId = created.PublicId,
                    IsActive = false
                });

            Assert.False(closed.IsActive);

            var studentServices = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                studentServices.ExamService.GetExamForStudentAsync(created.Id));
        }

        [Fact]
        public async Task Delete_RemovesAnExamWithoutAttempts()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, teacher.Id);

            var created = await services.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            await services.ExamService.AddQuestionToExam(
                QuestionRequestFor(created.Id));

            await services.ExamService.DeleteAsync(created.PublicId);

            Assert.Empty(db.Context.Exam);
            Assert.Empty(db.Context.questions);
        }

        [Fact]
        public async Task Delete_RejectsAnExamWithAttempts()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, teacher.Id);

            var created = await services.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            await db.ExamAttempts.AddAsync(
                ExamAttempt.Create(created.Id, student.Id, 8));
            await db.Context.SaveChangesAsync();

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.ExamService.DeleteAsync(created.PublicId));
        }

        [Fact]
        public async Task GetResults_ReturnsEachAttemptWithTheStudent()
        {
            await using var db = new TestDatabase();
            var teacher = await db.AddTeacherAsync();
            var student = await db.AddStudentAsync();
            var course = await SeedCourseAsync(db, teacher);

            var services = new TestServices(db, teacher.Id);

            var created = await services.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            await db.ExamAttempts.AddAsync(
                ExamAttempt.Create(created.Id, student.Id, 8));
            await db.Context.SaveChangesAsync();

            var results = await services.ExamService
                .GetResultsAsync(created.PublicId);

            Assert.Equal("Quiz 1", results.Title);

            var attempt = Assert.Single(results.Attempts);
            Assert.Equal("Sara Adel", attempt.StudentName);
            Assert.Equal(8, attempt.TotalMarks);
        }
    }
}
