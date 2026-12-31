using Microsoft.EntityFrameworkCore;
using Modrsina.Domain.Entities.Modrsina.Domain.Entities;
using Modrsina.Domain.Interfaces;
using Modrsina.Infrastructure.Data;

namespace Modrsina.Infrastructure.Repositories
{
    public class VedioRepo : IVedioRepo
    {
        private readonly ModrsinadbContext _context;

        public VedioRepo(ModrsinadbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Vedio video)
        {
            await _context.Vedio.AddAsync(video);
        }

        public async Task<Vedio?> GetByPublicIdAsync(Guid publicId)
        {
            return await _context.Vedio
                .FirstOrDefaultAsync(x => x.PublicId == publicId);
        }

        public async Task<List<Vedio>> GetByCourseIdAsync(int courseId)
        {
            return await _context.Vedio
                .AsNoTracking()
                .Where(x => x.CourseId == courseId)
                .OrderBy(x => x.Order)
                .ToListAsync();
        }

        public Task UpdateAsync(Vedio video)
        {
            _context.Vedio.Update(video);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Vedio video)
        {
            _context.Vedio.Remove(video);
            return Task.CompletedTask;
        }
    }
}
