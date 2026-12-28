using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class ExamFlowTests
    {
        private static QuestionRequest QuestionRequestFor(int examId)
        {
            var request = new QuestionRequest { examId = examId };

            request.addQuestionDtos.Add(new AddQuestionDto
            {
                Title = "What is 2 + 2?",
                QuestionExplain = "Simple addition",
                QuestionDegree = 5,
                QuestionType = QuestionType.MCQ
            });

            return request;
        }

        [Fact]
        public async Task AddQuestion_RejectsExamOfAnotherTeacher()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();
            var other = await db.AddTeacherAsync(
                "Hany",
                "Samir",
                "01000000009",
                "other@modrsina.test");

            var course = Course.Create("Math", "Primary math", owner.Id, 100, Level.Primary);
            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            var exam = new Exam("Quiz 1", 30, course.Id);
            await db.Exams.AddAsync(exam);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, other.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.ExamService.AddQuestionToExam(QuestionRequestFor(exam.Id)));

            Assert.Empty(db.Context.questions);
        }

        [Fact]
        public async Task AddQuestion_AddsQuestions_ForOwnExam()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();

            var course = Course.Create("Math", "Primary math", owner.Id, 100, Level.Primary);
            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            var exam = new Exam("Quiz 1", 30, course.Id);
            await db.Exams.AddAsync(exam);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, owner.Id);

            await services.ExamService.AddQuestionToExam(QuestionRequestFor(exam.Id));

            Assert.Single(db.Context.questions);
        }

        [Fact]
        public async Task AddQuestion_RejectsUnknownExam()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();
            var services = new TestServices(db, owner.Id);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                services.ExamService.AddQuestionToExam(QuestionRequestFor(999)));
        }
    }
}
