using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class CourseEnrollmentRepo : ICourseEnrollmentRepo
    {
        private readonly ModrsinadbContext _context;

        public CourseEnrollmentRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(CourseEnrollment enrollment)
        {
            await _context.CourseEnrollments.AddAsync(enrollment);
        }

        public async Task<CourseEnrollment?> GetAsync(int courseId, int studentId)
        {
            return await _context.CourseEnrollments
                .FirstOrDefaultAsync(x =>
                    x.CourseId == courseId &&
                    x.StudentId == studentId);
        }

        public async Task<bool> ExistsAsync(int courseId, int studentId)
        {
            return await _context.CourseEnrollments
                .AnyAsync(x =>
                    x.CourseId == courseId &&
                    x.StudentId == studentId);
        }

        public async Task<List<CourseEnrollment>> GetByCourseIdAsync(int courseId)
        {
            return await _context.CourseEnrollments
                .AsNoTracking()
                .Include(x => x.Student)
                .Where(x => x.CourseId == courseId)
                .OrderBy(x => x.EnrolledAt)
                .ToListAsync();
        }

        public async Task<List<CourseEnrollment>> GetByStudentIdAsync(int studentId)
        {
            return await _context.CourseEnrollments
                .AsNoTracking()
                .Where(x => x.StudentId == studentId)
                .OrderByDescending(x => x.EnrolledAt)
                .ToListAsync();
        }
    }
}
