using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;
using Modrsina.Application.Mappers;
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
            var questions = QuestionMapper.ToEntities(
                questionRequest.addQuestionDtos,
                questionRequest.examId
            );

            await _questionRepo.AddQuestionsAsync(questions);
        }
    }
}
