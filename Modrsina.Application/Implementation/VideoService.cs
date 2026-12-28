using Modrsina.Application.DTOs;
using Modrsina.Application.Exceptions;
using Modrsina.Application.Interface;

namespace Modrsina.Application.Implementation
{
    public class VideoService(IBunnyStreamService bunnyStreamService) : IVideoService
    {
        private readonly IBunnyStreamService _bunnyStreamService = bunnyStreamService;

        public async Task<VideoUploadResultDto> UploadAsync(
            IImageFile file,
            CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0)
                throw new BadRequestException("Please select a video.");

            try
            {
                await using var stream = file.OpenReadStream();

                var videoId = await _bunnyStreamService.UploadVideoAsync(
                    file.FileName,
                    stream,
                    cancellationToken);

                return new VideoUploadResultDto
                {
                    BunnyVideoId = videoId,
                    Message = "Video uploaded successfully."
                };
            }
            catch (HttpRequestException)
            {
                throw new BadGatewayException("Bunny upload failed.");
            }
        }
    }
}
