using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IExamService
    {
        Task AddAsync(AddExamDto examDto);
        Task AddQuestionToExam(QuestionRequest questionRequest);
        Task<ExamForStudentDto> GetExamForStudentAsync(int examId);
        Task<ExamResultDto> SubmitAsync(int examId, SubmitExamDto dto);
        Task<List<ExamResultDto>> GetMyAttemptsAsync(int examId);
        Task<ExamReviewDto> GetReviewAsync(int attemptId);
    }
}
