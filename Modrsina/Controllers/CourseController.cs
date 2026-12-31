using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController(ICourseService courseService) : ControllerBase
    {
        private readonly ICourseService _courseService = courseService;

        // Teacher Action 
        [Authorize(Roles = "Teacher")]
        [HttpPost("create-course")]
        public async Task<IActionResult> CreateCourse([FromBody]AddCourseDto dto)
        {
            var result = await _courseService.AddCourseAsync(dto);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut]
        public async Task<IActionResult> UpdateCourse([FromBody] UpdateCourseDto dto)
        {
            var result = await _courseService.UpdateAsync(dto);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpDelete("{publicId:guid}")]
        public async Task<IActionResult> DeleteCourse(Guid publicId)
        {
            await _courseService.DeleteAsync(publicId);
            return NoContent();
        }

        [Authorize(Roles = "Teacher,Student")]
        [HttpGet("{publicId:guid}")]
        public async Task<IActionResult> GetCourse(Guid publicId)
        {
            var result = await _courseService.GetCourseDetailsAsync(publicId);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut("{publicId:guid}/closed")]
        public async Task<IActionResult> SetClosed(
            Guid publicId,
            [FromBody] SetCourseClosedDto dto)
        {
            var result = await _courseService.SetClosedAsync(publicId, dto.Closed);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{publicId:guid}/blocked")]
        public async Task<IActionResult> SetBlocked(
            Guid publicId,
            [FromBody] SetCourseBlockedDto dto)
        {
            var result = await _courseService.SetBlockedAsync(publicId, dto.Blocked);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut("{publicId:guid}/image")]
        public async Task<IActionResult> SetImage(Guid publicId, IFormFile file)
        {
            var result = await _courseService.SetImageAsync(
                publicId,
                new Modrsina.Adapters.FormFileAdapter(file));

            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpGet("{publicId:guid}/students")]
        public async Task<IActionResult> GetStudents(Guid publicId)
        {
            var result = await _courseService.GetStudentsAsync(publicId);
            return Ok(result);
        }

        // Student Actions 
        [Authorize(Roles = "Student")]
        [HttpGet("my-courses")]
        public async Task<IActionResult> GetMyCourses()
        {
            var result = await _courseService.GetEnrolledCoursesAsync();
            return Ok(result);
        }

        // Both Actions
    }
}
