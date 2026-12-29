using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IVideoService
    {
        Task<VideoUploadResultDto> UploadAsync(
            IImageFile file,
            int courseId,
            CancellationToken cancellationToken = default);

        Task<VideoUploadSessionDto> CreateUploadSessionAsync(
            CreateVideoUploadDto dto,
            CancellationToken cancellationToken = default);

        Task<VideoUploadResultDto> CompleteUploadAsync(
            CompleteVideoUploadDto dto,
            CancellationToken cancellationToken = default);

        Task<int> SyncDurationAsync(Guid publicId);

        Task<VideoWatchDto> GetForStudentAsync(Guid publicId);
    }
}
