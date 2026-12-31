using Modrsina.Domain.Entities;

namespace Modrsina.Domain.Interfaces
{
    public interface IExamAttemptRepo
    {
        Task AddAsync(ExamAttempt attempt);

        Task<ExamAttempt?> GetByIdAsync(int id);

        Task<List<ExamAttempt>> GetByExamAndStudentAsync(
            int examId,
            int studentId);

        Task<List<ExamAttempt>> GetByExamAsync(int examId);

        Task<int> CountAsync(int examId, int studentId);
    }
}
