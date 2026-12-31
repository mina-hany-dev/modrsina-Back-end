using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation
{
    public class ExamService(
        IQuestionRepo questionRepo,
        IJwtTokenService jwtTokenService,
        IExam exam,
        ICourse course,
        IUnitOfWork unitOfWork,
        IUserRepo userRepo,
        ICourseEnrollmentRepo enrollmentRepo,
        IExamAttemptRepo examAttemptRepo,
        IExamAttemptTokenService attemptTokenService) : IExamService
    {
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IExam _exam = exam;
        private readonly ICourse _course = course;
        private readonly IQuestionRepo _questionRepo = questionRepo;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IUserRepo _userRepo = userRepo;
        private readonly ICourseEnrollmentRepo _enrollmentRepo = enrollmentRepo;
        private readonly IExamAttemptRepo _examAttemptRepo = examAttemptRepo;
        private readonly IExamAttemptTokenService _attemptTokenService = attemptTokenService;

        private const int AttemptsAllowedPerStudent = 1;
        private const int AttemptGraceMinutes = 2;

        public async Task<Examdto> AddAsync(AddExamDto examDto)
        {
            int userId = _jwtTokenService.GetIdByJwt();

            // Get course
            var course = await _course.GetCourseByIdAsync(examDto.CourseId);

            if (course == null)
                throw new NotFoundException("Course not found.");

            // Verify course ownership
            if (course.TeacherId != userId)
                throw new ForbiddenException(
                    "You are not authorized to add an exam to this course.");

            // Create Exam
            var exam = new Exam(examDto.Title,examDto.DurationInMinutes,examDto.CourseId,examDto.Description);

            // Save
            await _exam.AddAsync(exam);

            await _unitOfWork.SaveChangesAsync();

            return ExamMapper.ToDto(exam);
        }

        public async Task AddQuestionToExam(QuestionRequest questionRequest)
        {
            int userId = _jwtTokenService.GetIdByJwt();

            var exam = await _exam.GetByIdAsync(questionRequest.examId);

            if (exam == null)
                throw new NotFoundException("Exam not found.");

            var course = await _course.GetCourseByIdAsync(exam.CourseId);

            if (course == null)
                throw new NotFoundException("Course not found.");

            if (course.TeacherId != userId)
                throw new ForbiddenException(
                    "You are not authorized to add a question to this exam.");

            if (questionRequest.addQuestionDtos.Count == 0)
                throw new BadRequestException("At least one question is required.");

            List<Question> questions;

            try
            {
                questions = QuestionMapper.ToEntities(
                    questionRequest.addQuestionDtos,
                    questionRequest.examId);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            await _questionRepo.AddQuestionsAsync(questions);

            var all = await _questionRepo.GetByExamIdAsync(questionRequest.examId);

            exam.UpdateTotalMarks(all.Sum(x => x.QuestionDegree));

            await _exam.UpdateAsync(exam);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ExamForStudentDto> GetExamForStudentAsync(int examId)
        {
            var student = await GetCurrentStudentAsync();

            var exam = await GetExamForStudentOrThrowAsync(examId, student);

            await EnsureAttemptsLeftAsync(exam.Id, student.Id);

            var questions = await _questionRepo.GetByExamIdAsync(examId);

            var expiresAt = exam.DurationInMinutes > 0
                ? DateTimeOffset.UtcNow.AddMinutes(
                    exam.DurationInMinutes + AttemptGraceMinutes)
                : (DateTimeOffset?)null;

            var ticket = new ExamAttemptTicket
            {
                ExamId = exam.Id,
                StudentId = student.Id,
                ExpiresAt = expiresAt
            };

            return new ExamForStudentDto
            {
                PublicId = exam.PublicId,
                Title = exam.Title,
                Description = exam.Description,
                DurationInMinutes = exam.DurationInMinutes,
                AttemptToken = _attemptTokenService.Create(ticket),
                ExpireAt = expiresAt?.ToUnixTimeSeconds() ?? 0,
                Questions = questions.Select(ToQuestionDto).ToList()
            };
        }

        public async Task<ExamResultDto> SubmitAsync(int examId, SubmitExamDto dto)
        {
            var student = await GetCurrentStudentAsync();

            var exam = await GetExamForStudentOrThrowAsync(examId, student);

            if (dto.Answers.Count == 0)
                throw new BadRequestException("At least one answer is required.");

            if (dto.Answers.Select(x => x.QuestionId).Distinct().Count()
                != dto.Answers.Count)
            {
                throw new BadRequestException(
                    "The same question is answered more than once.");
            }

            var questions = await _questionRepo.GetByExamIdAsync(examId);

            if (questions.Count == 0)
                throw new BadRequestException("This exam has no questions.");

            var questionsById = questions.ToDictionary(x => x.Id);

            foreach (var answer in dto.Answers)
            {
                if (!questionsById.TryGetValue(answer.QuestionId, out var question))
                    throw new BadRequestException(
                        $"Question {answer.QuestionId} does not belong to this exam.");

                if (answer.SelectedOptionId.HasValue &&
                    question.Options.All(x => x.Id != answer.SelectedOptionId.Value))
                {
                    throw new BadRequestException(
                        $"Option {answer.SelectedOptionId} does not belong to question {question.Id}.");
                }
            }

            await EnsureAttemptsLeftAsync(exam.Id, student.Id);

            EnsureAttemptIsOnTime(dto.AttemptToken, exam.Id, student.Id);

            var attempt = ExamAttempt.Create(
                exam.Id,
                student.Id,
                questions.Sum(x => x.QuestionDegree));

            foreach (var answer in dto.Answers)
            {
                var question = questionsById[answer.QuestionId];

                var studentAnswer = attempt.AddAnswer(
                    question.Id,
                    answer.SelectedOptionId,
                    answer.TrueFalseAnswer);

                studentAnswer.Grade(question);
            }

            attempt.Grade();

            await _examAttemptRepo.AddAsync(attempt);
            await _unitOfWork.SaveChangesAsync();

            return ToResult(attempt);
        }

        public async Task<List<ExamResultDto>> GetMyAttemptsAsync(int examId)
        {
            var student = await GetCurrentStudentAsync();

            var attempts = await _examAttemptRepo
                .GetByExamAndStudentAsync(examId, student.Id);

            return attempts.Select(ToResult).ToList();
        }

        public async Task<ExamReviewDto> GetReviewAsync(int attemptId)
        {
            var student = await GetCurrentStudentAsync();

            var attempt = await _examAttemptRepo.GetByIdAsync(attemptId);

            if (attempt is null)
                throw new NotFoundException("Attempt not found.");

            if (attempt.StudentId != student.Id)
                throw new ForbiddenException("This attempt is not yours.");

            if (!attempt.IsGraded)
                throw new BadRequestException("This attempt is not graded yet.");

            var exam = await _exam.GetByIdAsync(attempt.ExamId);

            return new ExamReviewDto
            {
                Result = ToResult(attempt),
                ExamTitle = exam?.Title ?? string.Empty,
                Questions = attempt.Answers
                    .OrderBy(x => x.QuestionId)
                    .Select(ToReviewQuestion)
                    .ToList()
            };
        }

        public async Task<List<Examdto>> GetCourseExamsAsync(Guid coursePublicId)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var course = await GetOwnedCourseAsync(coursePublicId, teacherId);

            var exams = await _exam.GetByCourseIdAsync(course.Id);

            return exams
                .OrderByDescending(x => x.CreatedAt)
                .Select(ExamMapper.ToDto)
                .ToList();
        }

        public async Task<ExamDetailsDto> GetExamDetailsAsync(Guid publicId)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var exam = await GetOwnedExamAsync(publicId, teacherId);

            var questions = await _questionRepo.GetByExamIdAsync(exam.Id);

            return new ExamDetailsDto
            {
                Exam = ExamMapper.ToDto(exam),
                Questions = questions.Select(ToQuestionDto).ToList()
            };
        }

        public async Task<Examdto> UpdateAsync(UpdateExamDto dto)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var exam = await GetOwnedExamAsync(dto.PublicId, teacherId);

            try
            {
                exam.UpdateDetails(dto.Title, dto.Description, dto.DurationInMinutes);
            }
            catch (ArgumentException ex)
            {
                throw new BadRequestException(ex.Message);
            }

            await _exam.UpdateAsync(exam);
            await _unitOfWork.SaveChangesAsync();

            return ExamMapper.ToDto(exam);
        }

        public async Task<Examdto> SetActiveAsync(SetExamActiveDto dto)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var exam = await GetOwnedExamAsync(dto.PublicId, teacherId);

            if (dto.IsActive)
                exam.Activate();
            else
                exam.Deactivate();

            await _exam.UpdateAsync(exam);
            await _unitOfWork.SaveChangesAsync();

            return ExamMapper.ToDto(exam);
        }

        public async Task DeleteAsync(Guid publicId)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var exam = await GetOwnedExamAsync(publicId, teacherId);

            var attempts = await _examAttemptRepo.GetByExamAsync(exam.Id);

            if (attempts.Count > 0)
                throw new BadRequestException(
                    "This exam has attempts. Close it instead of deleting it.");

            var questions = await _questionRepo.GetByExamIdAsync(exam.Id);

            foreach (var question in questions)
                await _questionRepo.DeleteAsync(question.Id);

            await _exam.DeleteAsync(exam.Id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ExamResultsDto> GetResultsAsync(Guid publicId)
        {
            var teacherId = await GetCurrentTeacherIdAsync();

            var exam = await GetOwnedExamAsync(publicId, teacherId);

            var attempts = await _examAttemptRepo.GetByExamAsync(exam.Id);

            return new ExamResultsDto
            {
                PublicId = exam.PublicId,
                Title = exam.Title,
                TotalMarks = exam.TotalMarks,
                Attempts = attempts.Select(ToAttemptResult).ToList()
            };
        }

        private async Task<int> GetCurrentTeacherIdAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Teacher)
                throw new ForbiddenException("Teacher account required.");

            return userId;
        }

        private async Task<Course> GetOwnedCourseAsync(
            Guid publicId,
            int teacherId)
        {
            var course = await _course.GetCourseByPublicIdAsync(publicId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            if (course.TeacherId != teacherId)
                throw new ForbiddenException(
                    "You are not authorized to manage this course.");

            return course;
        }

        private async Task<Exam> GetOwnedExamAsync(
            Guid publicId,
            int teacherId)
        {
            var exam = await _exam.GetByPublicIdAsync(publicId);

            if (exam is null)
                throw new NotFoundException("Exam not found.");

            var course = await _course.GetCourseByIdAsync(exam.CourseId);

            if (course is null || course.TeacherId != teacherId)
                throw new ForbiddenException(
                    "You are not authorized to manage this exam.");

            return exam;
        }

        private async Task EnsureAttemptsLeftAsync(int examId, int studentId)
        {
            var used = await _examAttemptRepo.CountAsync(examId, studentId);

            if (used >= AttemptsAllowedPerStudent)
                throw new BadRequestException(
                    "You have already submitted this exam.");
        }

        private void EnsureAttemptIsOnTime(
            string attemptToken,
            int examId,
            int studentId)
        {
            if (string.IsNullOrWhiteSpace(attemptToken))
                throw new BadRequestException(
                    "Start the exam before submitting your answers.");

            var ticket = _attemptTokenService.Read(attemptToken);

            if (ticket is null ||
                ticket.ExamId != examId ||
                ticket.StudentId != studentId)
            {
                throw new BadRequestException("Invalid exam session.");
            }

            if (ticket.ExpiresAt.HasValue &&
                ticket.ExpiresAt.Value <= DateTimeOffset.UtcNow)
            {
                throw new BadRequestException("The exam time is over.");
            }
        }

        private static ExamAttemptResultDto ToAttemptResult(ExamAttempt attempt)
        {
            return new ExamAttemptResultDto
            {
                PublicId = attempt.PublicId,
                StudentName = $"{attempt.Student.FirstName} {attempt.Student.LastName}",
                StudentPhone = attempt.Student.PhoneNumber,
                Score = attempt.Score,
                TotalMarks = attempt.TotalMarks,
                SubmittedAt = attempt.SubmittedAt
            };
        }

        private async Task<Student> GetCurrentStudentAsync()
        {
            var userId = _jwtTokenService.GetIdByJwt();

            var user = await _userRepo.GetByIdAsync(userId);

            if (user is not Student student)
                throw new ForbiddenException("Student account required.");

            return student;
        }

        private async Task<Exam> GetExamForStudentOrThrowAsync(
            int examId,
            Student student)
        {
            var exam = await _exam.GetByIdAsync(examId);

            if (exam is null)
                throw new NotFoundException("Exam not found.");

            if (!exam.IsActive)
                throw new BadRequestException("This exam is not active.");

            var course = await _course.GetCourseByIdAsync(exam.CourseId);

            if (course is null)
                throw new NotFoundException("Course not found.");

            var isEnrolled = await _enrollmentRepo
                .ExistsAsync(course.Id, student.Id);

            if (!isEnrolled)
                throw new ForbiddenException(
                    "You are not enrolled in this course.");

            return exam;
        }

        private static ExamQuestionDto ToQuestionDto(Question question)
        {
            return new ExamQuestionDto
            {
                Id = question.Id,
                Title = question.Title,
                QuestionExplain = question.QuestionExplain,
                QuestionDegree = question.QuestionDegree,
                QuestionType = question.QuestionType,
                Options = question.Options
                    .Select(x => new ExamQuestionOptionDto
                    {
                        Id = x.Id,
                        Text = x.Text
                    })
                    .ToList()
            };
        }

        private static ExamResultDto ToResult(ExamAttempt attempt)
        {
            return new ExamResultDto
            {
                AttemptId = attempt.Id,
                PublicId = attempt.PublicId,
                Score = attempt.Score,
                TotalMarks = attempt.TotalMarks,
                SubmittedAt = attempt.SubmittedAt
            };
        }

        private static ExamReviewQuestionDto ToReviewQuestion(StudentAnswer answer)
        {
            var question = answer.Question;

            return new ExamReviewQuestionDto
            {
                QuestionId = question.Id,
                Title = question.Title,
                QuestionExplain = question.QuestionExplain,
                QuestionDegree = question.QuestionDegree,
                QuestionType = question.QuestionType,
                StudentAnswer = DescribeAnswer(
                    question,
                    answer.SelectedOptionId,
                    answer.TrueFalseAnswer),
                CorrectAnswer = DescribeCorrectAnswer(question),
                IsCorrect = answer.IsCorrect,
                AwardedDegree = answer.AwardedDegree
            };
        }

        private static string? DescribeAnswer(
            Question question,
            int? selectedOptionId,
            bool? trueFalseAnswer)
        {
            if (question.QuestionType == Domain.enums.QuestionType.TF)
            {
                return trueFalseAnswer.HasValue
                    ? (trueFalseAnswer.Value ? "True" : "False")
                    : null;
            }

            if (!selectedOptionId.HasValue)
                return null;

            return question.Options
                .FirstOrDefault(x => x.Id == selectedOptionId.Value)?
                .Text;
        }

        private static string DescribeCorrectAnswer(Question question)
        {
            if (question.QuestionType == Domain.enums.QuestionType.TF)
            {
                return question.CorrectAnswer.HasValue
                    ? (question.CorrectAnswer.Value ? "True" : "False")
                    : string.Empty;
            }

            return question.Options
                .FirstOrDefault(x => x.IsCorrect)?
                .Text ?? string.Empty;
        }
    }
}
