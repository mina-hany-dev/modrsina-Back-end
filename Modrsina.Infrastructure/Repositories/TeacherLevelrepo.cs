using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities;
using Modrsina.Domain.enums;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Infrastructure.Repositories
{
    public class TeacherLevelrepo(ModrsinadbContext context) : ITeacherLevel
    {
        private readonly ModrsinadbContext _context = context;
        public async Task AddAsync(TeacherLevels teacherLevel)
        {
            await _context.TeacherLevels.AddAsync(teacherLevel);
        }
        public async Task<List<TeacherLevels>> GetLevlesByTeacherId(int Id)
        {
            return await _context.TeacherLevels
                .Where(x => x.TeacherId == Id)
                .ToListAsync();
        }

        public async Task<TeacherLevels?> GetByTeacherIdAndLevelAsync(
            int teacherId,
            Level level)
        {
            return await _context.TeacherLevels
                .FirstOrDefaultAsync(x =>
                    x.TeacherId == teacherId &&
                    x.Level == level);
        }
    
        public Task DeleteAsync(TeacherLevels teacherLevel)
        {
            _context.TeacherLevels.Remove(teacherLevel);
            return Task.CompletedTask;
        }
}
}
