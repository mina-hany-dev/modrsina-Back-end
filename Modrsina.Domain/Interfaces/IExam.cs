using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Domain.Interfaces
{
    public interface IExam
    {
        Task<Exam?> GetByIdAsync(int id);

        Task<IEnumerable<Exam>> GetByCourseIdAsync(int courseId);

        Task AddAsync(Exam exam);

        Task UpdateAsync(Exam exam);

        Task DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);

        Task<Exam?> GetByPublicIdAsync(Guid publicId);
    }
}
