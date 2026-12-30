using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using System;

namespace Modrsina.Infrastructure.Repositories
{
    public class TeacherStudentRepo : ITeacherStudent
    {
        private readonly ModrsinadbContext _context;

        public TeacherStudentRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(TeacherStudent teacherStudent)
        {
            await _context.TeacherStudents.AddAsync(teacherStudent);
        }

        public async Task<TeacherStudent?> GetByIdAsync(int id)
        {
            return await _context.TeacherStudents
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<TeacherStudent?> GetByTeacherAndStudentAsync(
            int teacherId, int studentId)
        {
            return await _context.TeacherStudents
                .FirstOrDefaultAsync(x =>
                    x.TeacherId == teacherId &&
                    x.StudentId == studentId);
        }

        public async Task<List<TeacherStudent>> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.TeacherStudents
                .Where(x => x.TeacherId == teacherId)
                .ToListAsync();
        }

        public async Task<List<TeacherStudent>> GetByStudentIdAsync(int studentId)
        {
            return await _context.TeacherStudents
                .Where(x => x.StudentId == studentId)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int teacherId, int studentId)
        {
            return await _context.TeacherStudents
                .AnyAsync(x =>
                    x.TeacherId == teacherId &&
                    x.StudentId == studentId);
        }

        public Task DeleteAsync(TeacherStudent teacherStudent)
        {
            _context.TeacherStudents.Remove(teacherStudent);
            return Task.CompletedTask;
        }
        public async Task<List<TeacherStudent>> GetWithStudentsByTeacherIdAsync(
            int teacherId)
        {
            return await _context.TeacherStudents
                .AsNoTracking()
                .Include(x => x.Student)
                .Where(x => x.TeacherId == teacherId)
                .OrderByDescending(x => x.JoinedAt)
                .ToListAsync();
        }

        public async Task<List<Teacher>> GetTeachersByStudentIdAsync(int studentId)
        {
            return await _context.TeacherStudents
                .AsNoTracking()
                .Where(x => x.StudentId == studentId)
                .OrderByDescending(x => x.JoinedAt)
                .Select(x => x.Teacher)
                .ToListAsync();
        }
        public async Task RemoveStudentDataAsync(int teacherId, int studentId)
        {
            var attempts = await _context.ExamAttempts
                .Where(x => x.StudentId == studentId
                         && x.Exam.Course.TeacherId == teacherId)
                .ToListAsync();

            var enrollments = await _context.CourseEnrollments
                .Where(x => x.StudentId == studentId
                         && x.Course.TeacherId == teacherId)
                .ToListAsync();

            var relations = await _context.TeacherStudents
                .Where(x => x.StudentId == studentId
                         && x.TeacherId == teacherId)
                .ToListAsync();

            _context.ExamAttempts.RemoveRange(attempts);
            _context.CourseEnrollments.RemoveRange(enrollments);
            _context.TeacherStudents.RemoveRange(relations);
        }
    }
}