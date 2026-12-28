using Microsoft.EntityFrameworkCore;
using Modrsina.Application.Interface;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class QuestionRepo : IQuestionRepo
    {
        private readonly ModrsinadbContext _context;

        public QuestionRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task<Question?> GetByIdAsync(int id)
        {
            return await _context.questions
                .FirstOrDefaultAsync(q => q.Id == id);
        }

        public async Task<IEnumerable<Question>> GetAllAsync()
        {
            return await _context.questions
                .ToListAsync();
        }

        public async Task AddAsync(Question question)
        {
            await _context.questions.AddAsync(question);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Question question)
        {
            _context.questions.Update(question);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var question = await _context.questions.FindAsync(id);

            if (question == null)
                return;

            _context.questions.Remove(question);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Question>> GetByExamIdAsync(int examId)
        {
            return await _context.questions
                .Include(x => x.Options)
                .Where(x => x.ExamId == examId)
                .OrderBy(x => x.Id)
                .ToListAsync();
        }

        public async Task AddQuestionsAsync(List<Question> questions)
        {
            await _context.questions.AddRangeAsync(questions);
            await _context.SaveChangesAsync();
        }
    }
}