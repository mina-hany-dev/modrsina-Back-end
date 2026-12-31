using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IExamService
    {
        Task<Examdto> AddAsync(AddExamDto examDto);
        Task AddQuestionToExam(QuestionRequest questionRequest);
        Task<ExamForStudentDto> GetExamForStudentAsync(int examId);
        Task<ExamResultDto> SubmitAsync(int examId, SubmitExamDto dto);
        Task<List<ExamResultDto>> GetMyAttemptsAsync(int examId);
        Task<ExamReviewDto> GetReviewAsync(int attemptId);
        Task<List<Examdto>> GetCourseExamsAsync(Guid coursePublicId);
        Task<ExamDetailsDto> GetExamDetailsAsync(Guid publicId);
        Task<Examdto> UpdateAsync(UpdateExamDto dto);
        Task<Examdto> SetActiveAsync(SetExamActiveDto dto);
        Task DeleteAsync(Guid publicId);
        Task<ExamResultsDto> GetResultsAsync(Guid publicId);
    }
}
