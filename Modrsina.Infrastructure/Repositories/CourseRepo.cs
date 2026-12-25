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

        public async Task DeleteCourseAsync(int courseId)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
            {
                throw new KeyNotFoundException(
                    $"Course with ID {courseId} was not found.");
            }

            _context.Courses.Remove(course);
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

        public async Task UpdateCourseAsync(Course course)
        {
            var existingCourse = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == course.Id);

            if (existingCourse == null)
            {
                throw new KeyNotFoundException(
                    $"Course with ID {course.Id} was not found.");
            }

            // The tracked entity should be modified through
            // its domain behavior methods.
            // No SaveChanges here.
        }
        public async Task<int?> GetCourseIdByPublicIdAsync(
    Guid coursePublicId)
        {
            return await _context.Courses
                .Where(c => c.PublicId == coursePublicId)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync();
        }
    }
}
