using Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface IQuestionRepo
    {
        Task<Question?> GetByIdAsync(int id);
        Task<IEnumerable<Question>> GetAllAsync();
        Task AddAsync(Question question);
        Task UpdateAsync(Question question);
        Task DeleteAsync(int id);
        Task AddQuestionsAsync(List<Question> questions);
        Task<List<Question>> GetByExamIdAsync(int examId);
    }
}
