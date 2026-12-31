using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class ExamAttemptRepo : IExamAttemptRepo
    {
        private readonly ModrsinadbContext _context;

        public ExamAttemptRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(ExamAttempt attempt)
        {
            await _context.ExamAttempts.AddAsync(attempt);
        }

        public async Task<ExamAttempt?> GetByIdAsync(int id)
        {
            return await _context.ExamAttempts
                .Include(x => x.Answers)
                    .ThenInclude(x => x.Question)
                        .ThenInclude(x => x.Options)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<ExamAttempt>> GetByExamAndStudentAsync(
            int examId,
            int studentId)
        {
            return await _context.ExamAttempts
                .AsNoTracking()
                .Where(x => x.ExamId == examId && x.StudentId == studentId)
                .OrderByDescending(x => x.SubmittedAt)
                .ToListAsync();
        }

        public async Task<List<ExamAttempt>> GetByExamAsync(int examId)
        {
            return await _context.ExamAttempts
                .AsNoTracking()
                .Include(x => x.Student)
                .Where(x => x.ExamId == examId)
                .OrderByDescending(x => x.Score)
                .ThenBy(x => x.SubmittedAt)
                .ToListAsync();
        }

        public async Task<int> CountAsync(int examId, int studentId)
        {
            return await _context.ExamAttempts
                .AsNoTracking()
                .CountAsync(x => x.ExamId == examId && x.StudentId == studentId);
        }
    }
}
