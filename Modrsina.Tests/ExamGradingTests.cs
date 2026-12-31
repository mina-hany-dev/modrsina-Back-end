using Microsoft.EntityFrameworkCore;
using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Xunit;

namespace Modrsina.Tests
{
    public class ExamGradingTests
    {
        private static async Task<(Teacher teacher, Student student, Exam exam)> SetupAsync(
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
                await db.Context.SaveChangesAsync();
            }

            var exam = new Exam("Quiz 1", 30, course.Id);
            await db.Exams.AddAsync(exam);
            await db.Context.SaveChangesAsync();

            var request = new QuestionRequest { examId = exam.Id };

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

            var teacherServices = new TestServices(db, teacher.Id);
            await teacherServices.ExamService.AddQuestionToExam(request);

            return (teacher, student, exam);
        }

        private static (int mcqCorrectOptionId, int mcqQuestionId, int tfQuestionId) GetQuestionIds(
            TestDatabase db)
        {
            var questions = db.Context.questions
                .Include(x => x.Options)
                .OrderBy(x => x.Id)
                .ToList();

            var mcq = questions.First(x => x.QuestionType == QuestionType.MCQ);
            var tf = questions.First(x => x.QuestionType == QuestionType.TF);

            var correct = mcq.Options.Single(x => x.IsCorrect);

            return (correct.Id, mcq.Id, tf.Id);
        }

        private static async Task<string> StartExamAsync(
            TestServices services,
            int examId)
        {
            var exam = await services.ExamService.GetExamForStudentAsync(examId);

            return exam.AttemptToken;
        }

        [Fact]
        public async Task Submit_ScoresAutomatically()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);
            var ids = GetQuestionIds(db);

            var services = new TestServices(db, student.Id);

            var result = await services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
            {
                AttemptToken = await StartExamAsync(services, exam.Id),
                Answers =
                {
                    new SubmitAnswerDto
                    {
                        QuestionId = ids.mcqQuestionId,
                        SelectedOptionId = ids.mcqCorrectOptionId
                    },
                    new SubmitAnswerDto
                    {
                        QuestionId = ids.tfQuestionId,
                        TrueFalseAnswer = true
                    }
                }
            });

            Assert.Equal(5, result.Score);
            Assert.Equal(8, result.TotalMarks);
            Assert.NotEqual(0, result.AttemptId);
        }

        [Fact]
        public async Task Submit_StoresAttemptAndAnswers()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);
            var ids = GetQuestionIds(db);

            var services = new TestServices(db, student.Id);

            await services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
            {
                AttemptToken = await StartExamAsync(services, exam.Id),
                Answers =
                {
                    new SubmitAnswerDto
                    {
                        QuestionId = ids.mcqQuestionId,
                        SelectedOptionId = ids.mcqCorrectOptionId
                    }
                }
            });

            var attempt = Assert.Single(db.Context.ExamAttempts);
            Assert.True(attempt.IsGraded);
            Assert.Equal(5, attempt.Score);

            var answer = Assert.Single(db.Context.StudentAnswers);
            Assert.True(answer.IsCorrect);
            Assert.Equal(5, answer.AwardedDegree);
        }

        [Fact]
        public async Task Submit_RejectsSecondAttempt()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);
            var ids = GetQuestionIds(db);

            var services = new TestServices(db, student.Id);

            var submit = new SubmitExamDto
            {
                AttemptToken = await StartExamAsync(services, exam.Id),
                Answers =
                {
                    new SubmitAnswerDto
                    {
                        QuestionId = ids.tfQuestionId,
                        TrueFalseAnswer = false
                    }
                }
            };

            await services.ExamService.SubmitAsync(exam.Id, submit);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.ExamService.SubmitAsync(exam.Id, submit));

            var attempts = await services.ExamService.GetMyAttemptsAsync(exam.Id);

            Assert.Single(attempts);
            Assert.Equal(3, attempts[0].Score);
        }

        [Fact]
        public async Task Submit_RejectsWhenTheTimeIsOver()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);
            var ids = GetQuestionIds(db);

            var services = new TestServices(db, student.Id);

            var expired = services.ExamAttemptToken.Create(new ExamAttemptTicket
            {
                ExamId = exam.Id,
                StudentId = student.Id,
                ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-1)
            });

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
                {
                    AttemptToken = expired,
                    Answers =
                    {
                        new SubmitAnswerDto
                        {
                            QuestionId = ids.tfQuestionId,
                            TrueFalseAnswer = false
                        }
                    }
                }));
        }

        [Fact]
        public async Task Submit_WithoutATimeLimitHasNoExpiry()
        {
            await using var db = new TestDatabase();
            var (teacher, student, exam) = await SetupAsync(db);

            var openExam = new Exam("Open quiz", 0, exam.CourseId);
            await db.Exams.AddAsync(openExam);
            await db.Context.SaveChangesAsync();

            var openRequest = new QuestionRequest { examId = openExam.Id };

            openRequest.addQuestionDtos.Add(new AddQuestionDto
            {
                Title = "The earth is flat.",
                QuestionExplain = "True or false",
                QuestionDegree = 3,
                QuestionType = QuestionType.TF,
                CorrectAnswer = false
            });

            var teacherServices = new TestServices(db, teacher.Id);
            await teacherServices.ExamService.AddQuestionToExam(openRequest);

            var services = new TestServices(db, student.Id);

            var started = await services.ExamService.GetExamForStudentAsync(openExam.Id);

            Assert.Equal(0, started.ExpireAt);

            var openQuestion = db.Context.questions
                .Single(x => x.ExamId == openExam.Id);

            var result = await services.ExamService.SubmitAsync(openExam.Id, new SubmitExamDto
            {
                AttemptToken = started.AttemptToken,
                Answers =
                {
                    new SubmitAnswerDto
                    {
                        QuestionId = openQuestion.Id,
                        TrueFalseAnswer = false
                    }
                }
            });

            Assert.Equal(3, result.Score);
        }

        [Fact]
        public async Task Submit_RejectsWithoutAnAttemptToken()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);
            var ids = GetQuestionIds(db);

            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
                {
                    Answers =
                    {
                        new SubmitAnswerDto
                        {
                            QuestionId = ids.tfQuestionId,
                            TrueFalseAnswer = false
                        }
                    }
                }));
        }

        [Fact]
        public async Task GetExamForStudent_RejectsAfterTheAttemptIsUsed()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);
            var ids = GetQuestionIds(db);

            var services = new TestServices(db, student.Id);

            await services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
            {
                AttemptToken = await StartExamAsync(services, exam.Id),
                Answers =
                {
                    new SubmitAnswerDto
                    {
                        QuestionId = ids.tfQuestionId,
                        TrueFalseAnswer = false
                    }
                }
            });

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.ExamService.GetExamForStudentAsync(exam.Id));
        }

        [Fact]
        public async Task Submit_RejectsStudentThatIsNotEnrolled()
        {
            await using var db = new TestDatabase();
            var (_, _, exam) = await SetupAsync(db);
            var outsider = await db.AddStudentAsync(
                "Other", "Student", "01000000011", "other-student@modrsina.test");
            var ids = GetQuestionIds(db);

            var services = new TestServices(db, outsider.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
                {
                    Answers =
                    {
                        new SubmitAnswerDto
                        {
                            QuestionId = ids.tfQuestionId,
                            TrueFalseAnswer = false
                        }
                    }
                }));
        }

        [Fact]
        public async Task Submit_RejectsStudentOfTheTeacherWithoutEnrollment()
        {
            await using var db = new TestDatabase();
            var (teacher, student, exam) = await SetupAsync(db, enroll: false);
            var ids = GetQuestionIds(db);

            await db.TeacherStudents.AddAsync(
                TeacherStudent.Create(teacher.Id, student.Id));
            await db.Context.SaveChangesAsync();

            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
                {
                    Answers =
                    {
                        new SubmitAnswerDto
                        {
                            QuestionId = ids.tfQuestionId,
                            TrueFalseAnswer = false
                        }
                    }
                }));
        }

        [Fact]
        public async Task Submit_RejectsUnknownQuestion()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);

            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
                {
                    Answers =
                    {
                        new SubmitAnswerDto
                        {
                            QuestionId = 999,
                            TrueFalseAnswer = true
                        }
                    }
                }));
        }

        [Fact]
        public async Task Submit_RejectsTeacherAccount()
        {
            await using var db = new TestDatabase();
            var (teacher, _, exam) = await SetupAsync(db);
            var ids = GetQuestionIds(db);

            var services = new TestServices(db, teacher.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
                {
                    Answers =
                    {
                        new SubmitAnswerDto
                        {
                            QuestionId = ids.tfQuestionId,
                            TrueFalseAnswer = false
                        }
                    }
                }));
        }

        [Fact]
        public async Task Review_ShowsAnswersAndAwardedDegrees()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);
            var ids = GetQuestionIds(db);

            var services = new TestServices(db, student.Id);

            var submitted = await services.ExamService.SubmitAsync(exam.Id, new SubmitExamDto
            {
                AttemptToken = await StartExamAsync(services, exam.Id),
                Answers =
                {
                    new SubmitAnswerDto
                    {
                        QuestionId = ids.mcqQuestionId,
                        SelectedOptionId = ids.mcqCorrectOptionId
                    },
                    new SubmitAnswerDto
                    {
                        QuestionId = ids.tfQuestionId,
                        TrueFalseAnswer = true
                    }
                }
            });

            var review = await services.ExamService.GetReviewAsync(submitted.AttemptId);

            Assert.Equal("Quiz 1", review.ExamTitle);
            Assert.Equal(2, review.Questions.Count);

            var mcq = review.Questions.Single(x => x.QuestionType == QuestionType.MCQ);
            Assert.True(mcq.IsCorrect);
            Assert.Equal("4", mcq.CorrectAnswer);
            Assert.Equal("4", mcq.StudentAnswer);
            Assert.Equal(5, mcq.AwardedDegree);

            var tf = review.Questions.Single(x => x.QuestionType == QuestionType.TF);
            Assert.False(tf.IsCorrect);
            Assert.Equal("False", tf.CorrectAnswer);
            Assert.Equal("True", tf.StudentAnswer);
            Assert.Equal(0, tf.AwardedDegree);
        }

        [Fact]
        public async Task Review_RejectsAnotherStudentsAttempt()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);
            var outsider = await db.AddStudentAsync(
                "Other", "Student", "01000000011", "other-student@modrsina.test");
            var ids = GetQuestionIds(db);

            var studentServices = new TestServices(db, student.Id);
            var submitted = await studentServices.ExamService.SubmitAsync(
                exam.Id,
                new SubmitExamDto
                {
                    AttemptToken = await StartExamAsync(studentServices, exam.Id),
                    Answers =
                    {
                        new SubmitAnswerDto
                        {
                            QuestionId = ids.tfQuestionId,
                            TrueFalseAnswer = false
                        }
                    }
                });

            var outsiderServices = new TestServices(db, outsider.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                outsiderServices.ExamService.GetReviewAsync(submitted.AttemptId));
        }

        [Fact]
        public async Task Review_RejectsUnknownAttempt()
        {
            await using var db = new TestDatabase();
            var (_, student, _) = await SetupAsync(db);
            var services = new TestServices(db, student.Id);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                services.ExamService.GetReviewAsync(999));
        }

        [Fact]
        public async Task GetExamForStudent_ReturnsQuestionsAndOptions()
        {
            await using var db = new TestDatabase();
            var (_, student, exam) = await SetupAsync(db);
            var services = new TestServices(db, student.Id);

            var result = await services.ExamService.GetExamForStudentAsync(exam.Id);

            Assert.Equal("Quiz 1", result.Title);
            Assert.Equal(2, result.Questions.Count);

            var mcq = result.Questions.Single(x => x.QuestionType == QuestionType.MCQ);
            Assert.Equal(2, mcq.Options.Count);
            Assert.Equal(5, mcq.QuestionDegree);
        }

        [Fact]
        public async Task GetExamForStudent_RejectsStudentThatIsNotEnrolled()
        {
            await using var db = new TestDatabase();
            var (_, _, exam) = await SetupAsync(db);
            var outsider = await db.AddStudentAsync(
                "Other", "Student", "01000000011", "other-student@modrsina.test");
            var services = new TestServices(db, outsider.Id);

            await Assert.ThrowsAsync<ForbiddenException>(() =>
                services.ExamService.GetExamForStudentAsync(exam.Id));
        }

        [Fact]
        public async Task GetExamForStudent_AllowsStudentThatRedeemedTheCourseCode()
        {
            await using var db = new TestDatabase();
            var (teacher, student, exam) = await SetupAsync(db, enroll: false);
            var course = await db.Courses.GetCourseByIdAsync(exam.CourseId);

            var code = (await new TestServices(db, teacher.Id).CodeCourseService
                .CreateAsync(new CreateCourseCodesDto
                {
                    CoursePublicId = course!.PublicId,
                    Count = 1
                })).Single();

            var services = new TestServices(db, student.Id);

            await services.CodeCourseService.RedeemAsync(code.Code);

            var result = await services.ExamService.GetExamForStudentAsync(exam.Id);

            Assert.Equal("Quiz 1", result.Title);
            Assert.Equal(2, result.Questions.Count);
        }
    }
}
