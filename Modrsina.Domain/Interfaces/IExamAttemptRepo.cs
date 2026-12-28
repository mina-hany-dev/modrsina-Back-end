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
    }
}
