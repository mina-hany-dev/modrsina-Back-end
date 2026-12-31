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
