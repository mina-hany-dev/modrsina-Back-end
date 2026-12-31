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

        Task<List<VideoManagementDto>> GetCourseVideosAsync(int courseId);

        Task<VideoManagementDto> UpdateAsync(UpdateVideoDto dto);

        Task<List<VideoManagementDto>> ReorderAsync(ReorderVideosDto dto);

        Task<VideoManagementDto> SetActiveAsync(SetVideoActiveDto dto);

        Task DeleteAsync(Guid publicId);
    }
}
