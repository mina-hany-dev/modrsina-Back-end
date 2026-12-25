
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.Interface;

namespace Modrsina.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideosController : ControllerBase
    {
        private readonly IBunnyStreamService _bunnyStreamService;

        public VideosController(IBunnyStreamService bunnyStreamService)
        {
            _bunnyStreamService = bunnyStreamService;
        }

        [HttpPost("upload")]
        [RequestSizeLimit(500_000_000)] // 500 MB
        public async Task<IActionResult> Upload(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Please select a video.");

            try
            {
                await using var stream = file.OpenReadStream();

                var videoId = await _bunnyStreamService.UploadVideoAsync(
                    file.FileName,
                    stream,
                    cancellationToken);

                return Ok(new
                {
                    Message = "Video uploaded successfully.",
                    BunnyVideoId = videoId
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(502, new
                {
                    Message = "Bunny upload failed.",
                    Error = ex.Message
                });
            }
        }
    }
}
