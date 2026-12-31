using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Infrastructure.Repositories
{
    public class ExamRepo : IExam
    {
        private readonly ModrsinadbContext _context;

        public ExamRepo (ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task<Exam?> GetByIdAsync(int id)
        {
            return await _context.Exam
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<Exam>> GetByCourseIdAsync(int courseId)
        {
            return await _context.Exam
                .Where(e => e.CourseId == courseId)
                .ToListAsync();
        }

        public async Task AddAsync(Exam exam)
        {
            await _context.Exam.AddAsync(exam);
        }

        public async Task UpdateAsync(Exam exam)
        {
            _context.Exam.Update(exam);
        }

        public async Task DeleteAsync(int id)
        {
            var exam = await _context.Exam.FindAsync(id);

            if (exam == null)
                return;

            _context.Exam.Remove(exam);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Exam
                .AnyAsync(e => e.Id == id);
        }

        public async Task<Exam?> GetByPublicIdAsync(Guid publicId)
        {
            return await _context.Exam
                .FirstOrDefaultAsync(e => e.PublicId == publicId);
        }
    }
}
