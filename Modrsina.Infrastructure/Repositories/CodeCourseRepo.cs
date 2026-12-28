using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class CodeCourseRepo : ICodeCourseRepo
    {
        private readonly ModrsinadbContext _context;

        public CodeCourseRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(CodeCourse codeCourse)
        {
            await _context.CourseCodes.AddAsync(codeCourse);
        }

        public async Task<CodeCourse?> GetByCodeAsync(string code)
        {
            return await _context.CourseCodes
                .FirstOrDefaultAsync(x => x.Code == code);
        }

        public async Task<CodeCourse?> GetByIdAsync(int id)
        {
            return await _context.CourseCodes
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<CodeCourse>> GetByCourseIdAsync(int courseId)
        {
            return await _context.CourseCodes
                .Where(x => x.CourseId == courseId)
                .OrderByDescending(x => x.Id)
                .ToListAsync();
        }

        public async Task<bool> IsCodeExistsAsync(string code)
        {
            return await _context.CourseCodes
                .AnyAsync(x => x.Code == code);
        }

        public Task UpdateAsync(CodeCourse codeCourse)
        {
            _context.CourseCodes.Update(codeCourse);
            return Task.CompletedTask;
        }
    }
}
