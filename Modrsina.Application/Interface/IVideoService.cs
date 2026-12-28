using Modrsina.Application.DTOs;

namespace Modrsina.Application.Interface
{
    public interface IVideoService
    {
        Task<VideoUploadResultDto> UploadAsync(
            IImageFile file,
            CancellationToken cancellationToken = default);
    }
}
