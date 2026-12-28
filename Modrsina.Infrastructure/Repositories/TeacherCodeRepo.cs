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
    public class TeacherCodeRepo(ModrsinadbContext context) : ITeacherCode
    {
        private readonly ModrsinadbContext _context = context;
        public async Task<string> GetCode(int teacherId)
        {
            var teacherCode = await _context.TeacherCodes
                .FirstOrDefaultAsync(x => x.TeacherId == teacherId);

            return teacherCode?.Code ?? string.Empty;
        }

        public async Task<string> AddCodeAsync(TeacherCode teacherCode)
        {
            await _context.TeacherCodes.AddAsync(teacherCode);
            return teacherCode.Code;
        }

        public async Task<bool> IsCodeExistsAsync(string code)
        {
            return await _context.TeacherCodes
                .AnyAsync(x => x.Code == code);
        }
        public async Task<TeacherCode?> GetTeacherCode(string code)
        {
            return await _context.TeacherCodes
                .FirstOrDefaultAsync(x => x.Code == code);
        }

        public async Task<TeacherCode?> GetByTeacherIdAsync(int teacherId)
        {
            return await _context.TeacherCodes
                .FirstOrDefaultAsync(x => x.TeacherId == teacherId);
        }

        public Task UpdateAsync(TeacherCode teacherCode)
        {
            _context.TeacherCodes.Update(teacherCode);
            return Task.CompletedTask;
        }
    }
}
