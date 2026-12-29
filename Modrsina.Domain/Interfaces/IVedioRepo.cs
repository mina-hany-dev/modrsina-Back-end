using Modrsina.Domain.Entities.Modrsina.Domain.Entities;

namespace Modrsina.Domain.Interfaces
{
    public interface IVedioRepo
    {
        Task AddAsync(Vedio video);

        Task<Vedio?> GetByPublicIdAsync(Guid publicId);

        Task<List<Vedio>> GetByCourseIdAsync(int courseId);
    }
}
