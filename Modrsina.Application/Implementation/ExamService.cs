using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;

namespace Modrsina.Application.Implementation
{
    public class ExamService(IQuestionRepo questionRepo,IJwtTokenService jwtTokenService, IExam exam, ICourse course) : IExamService
    {
        private readonly IJwtTokenService _jwtTokenService = jwtTokenService;
        private readonly IExam _exam = exam;
        private readonly ICourse _course = course;
        private readonly IQuestionRepo _questionRepo = questionRepo;

        public async Task AddAsync(AddExamDto examDto)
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
        }
    }
}
