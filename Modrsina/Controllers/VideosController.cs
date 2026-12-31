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

        [Authorize(Roles = "Teacher")]
        [HttpGet("course/{courseId:int}")]
        public async Task<IActionResult> GetCourseVideos(int courseId)
        {
            var result = await _videoService.GetCourseVideosAsync(courseId);

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut]
        public async Task<IActionResult> UpdateVideo([FromBody] UpdateVideoDto dto)
        {
            var result = await _videoService.UpdateAsync(dto);

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut("reorder")]
        public async Task<IActionResult> ReorderVideos([FromBody] ReorderVideosDto dto)
        {
            var result = await _videoService.ReorderAsync(dto);

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut("active")]
        public async Task<IActionResult> SetVideoActive([FromBody] SetVideoActiveDto dto)
        {
            var result = await _videoService.SetActiveAsync(dto);

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpDelete("{publicId:guid}")]
        public async Task<IActionResult> DeleteVideo(Guid publicId)
        {
            await _videoService.DeleteAsync(publicId);

            return NoContent();
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost("{publicId:guid}/sync-duration")]
        public async Task<IActionResult> SyncDuration(Guid publicId)
        {
            var result = await _videoService.SyncDurationAsync(publicId);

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
