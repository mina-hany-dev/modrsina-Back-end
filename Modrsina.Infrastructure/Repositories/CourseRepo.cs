using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Infrastructure.Repositories
{
    public class CourseRepo : ICourse
    {
        private readonly ModrsinadbContext _context;

        public CourseRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task<int> AddCourseAsync(Course course)
        {
            await _context.Courses.AddAsync(course);

            return course.Id;
        }

        public Task DeleteCourseAsync(Course course)
        {
            _context.Courses.Remove(course);
            return Task.CompletedTask;
        }

        public async Task<List<Course>> GetCoursesWithTeacherId(
            int teacherId)
        {
            return await _context.Courses
                .Where(c => c.TeacherId == teacherId)
                .ToListAsync();
        }

        public async Task<Course?> GetCourseByIdAsync(int courseId)
        {
            return await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId);
        }

        public Task UpdateCourseAsync(Course course)
        {
            _context.Courses.Update(course);
            return Task.CompletedTask;
        }
        public async Task<Course?> GetCourseByPublicIdAsync(
            Guid coursePublicId)
        {
            return await _context.Courses
                .FirstOrDefaultAsync(c => c.PublicId == coursePublicId);
        }
    }
}
