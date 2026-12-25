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
            await _courseService.AddCourseAsync(dto);
            return Ok("Done");
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> updateCourse()
        {
            return Ok();
        }

        [Authorize]
        [HttpDelete]
        public async Task<IActionResult> DeleteCourse()
        {
            return Ok();
        }
        // Student Actions 
        [Authorize]
        [HttpPost]
        public async Task <IActionResult> BuyCourse()
        {
            return Ok();
        }
        // Both Actions
    }
}
