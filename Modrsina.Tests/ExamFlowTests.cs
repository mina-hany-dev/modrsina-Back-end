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

            var question = new AddQuestionDto
            {
                Title = "What is 2 + 2?",
                QuestionExplain = "Simple addition",
                QuestionDegree = 5,
                QuestionType = QuestionType.MCQ
            };

            question.Options.Add(new QuestionOptionDto { Text = "3" });
            question.Options.Add(new QuestionOptionDto { Text = "4", IsCorrect = true });

            request.addQuestionDtos.Add(question);

            return request;
        }

        [Fact]
        public async Task AddExam_SavesTheExam()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();

            var course = Course.Create("Math", "Primary math", owner.Id, 100, Level.Primary);
            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, owner.Id);

            await services.ExamService.AddAsync(new AddExamDto
            {
                Title = "Quiz 1",
                Description = "First quiz",
                DurationInMinutes = 30,
                CourseId = course.Id
            });

            var exam = Assert.Single(db.Context.Exam);
            Assert.Equal("Quiz 1", exam.Title);
            Assert.Equal(30, exam.DurationInMinutes);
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
        public async Task AddQuestion_StoresOptionsAndDegree()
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

            var question = Assert.Single(db.Context.questions);
            Assert.Equal(5, question.QuestionDegree);
            Assert.Null(question.CorrectAnswer);
            Assert.Equal(2, question.Options.Count);
            Assert.Single(question.Options.Where(x => x.IsCorrect));
        }

        [Fact]
        public async Task AddQuestion_StoresTrueFalseAnswer()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();

            var course = Course.Create("Math", "Primary math", owner.Id, 100, Level.Primary);
            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            var exam = new Exam("Quiz 1", 30, course.Id);
            await db.Exams.AddAsync(exam);
            await db.Context.SaveChangesAsync();

            var request = new QuestionRequest { examId = exam.Id };
            request.addQuestionDtos.Add(new AddQuestionDto
            {
                Title = "The earth is flat.",
                QuestionExplain = "True or false",
                QuestionDegree = 2,
                QuestionType = QuestionType.TF,
                CorrectAnswer = false
            });

            var services = new TestServices(db, owner.Id);
            await services.ExamService.AddQuestionToExam(request);

            var question = Assert.Single(db.Context.questions);
            Assert.False(question.CorrectAnswer);
            Assert.Empty(question.Options);
        }

        [Fact]
        public async Task AddQuestion_RejectsMcqWithoutSingleCorrectOption()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();

            var course = Course.Create("Math", "Primary math", owner.Id, 100, Level.Primary);
            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            var exam = new Exam("Quiz 1", 30, course.Id);
            await db.Exams.AddAsync(exam);
            await db.Context.SaveChangesAsync();

            var request = new QuestionRequest { examId = exam.Id };
            var question = new AddQuestionDto
            {
                Title = "What is 2 + 2?",
                QuestionExplain = "Simple addition",
                QuestionDegree = 5,
                QuestionType = QuestionType.MCQ
            };

            question.Options.Add(new QuestionOptionDto { Text = "3" });
            question.Options.Add(new QuestionOptionDto { Text = "4" });

            request.addQuestionDtos.Add(question);

            var services = new TestServices(db, owner.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.ExamService.AddQuestionToExam(request));

            Assert.Empty(db.Context.questions);
        }

        [Fact]
        public async Task AddQuestion_RejectsTrueFalseWithOptions()
        {
            await using var db = new TestDatabase();
            var owner = await db.AddTeacherAsync();

            var course = Course.Create("Math", "Primary math", owner.Id, 100, Level.Primary);
            await db.Courses.AddCourseAsync(course);
            await db.Context.SaveChangesAsync();

            var exam = new Exam("Quiz 1", 30, course.Id);
            await db.Exams.AddAsync(exam);
            await db.Context.SaveChangesAsync();

            var request = new QuestionRequest { examId = exam.Id };
            var question = new AddQuestionDto
            {
                Title = "The earth is flat.",
                QuestionExplain = "True or false",
                QuestionDegree = 2,
                QuestionType = QuestionType.TF,
                CorrectAnswer = true
            };

            question.Options.Add(new QuestionOptionDto { Text = "Yes" });

            request.addQuestionDtos.Add(question);

            var services = new TestServices(db, owner.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.ExamService.AddQuestionToExam(request));
        }

        [Fact]
        public async Task AddQuestion_RejectsEmptyQuestionList()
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

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.ExamService.AddQuestionToExam(
                    new QuestionRequest { examId = exam.Id }));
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
