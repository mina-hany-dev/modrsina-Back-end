using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Adapters;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideosController(IVideoService videoService) : ControllerBase
    {
        private readonly IVideoService _videoService = videoService;

        [Authorize(Roles = "Teacher")]
        [HttpPost("upload")]
        [RequestSizeLimit(500_000_000)]
        public async Task<IActionResult> Upload(
            IFormFile file,
            [FromForm] int courseId,
            CancellationToken cancellationToken)
        {
            var result = await _videoService.UploadAsync(
                new FormFileAdapter(file),
                courseId,
                cancellationToken);

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("upload-session")]
        public async Task<IActionResult> CreateUploadSession(
            [FromBody] CreateVideoUploadDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _videoService.CreateUploadSessionAsync(
                dto,
                cancellationToken);

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("upload-complete")]
        public async Task<IActionResult> CompleteUpload(
            [FromBody] CompleteVideoUploadDto dto,
            CancellationToken cancellationToken)
        {
            var result = await _videoService.CompleteUploadAsync(
                dto,
                cancellationToken);

            return Ok(result);
        }

        [Authorize(Roles = "Student")]
        [HttpGet("{publicId:guid}/watch")]
        public async Task<IActionResult> Watch(Guid publicId)
        {
            var result = await _videoService.GetForStudentAsync(publicId);

            return Ok(result);
        }
    }
}
