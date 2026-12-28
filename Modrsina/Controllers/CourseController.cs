using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Adapters;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Models;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController(
        ICourseService courseService,
        IPurchaseRequestService purchaseRequestService) : ControllerBase
    {
        private readonly ICourseService _courseService = courseService;
        private readonly IPurchaseRequestService _purchaseRequestService = purchaseRequestService;

        // Teacher Action 
        [Authorize(Roles = "Teacher")]
        [HttpPost("create-course")]
        public async Task<IActionResult> CreateCourse([FromBody]AddCourseDto dto)
        {
            await _courseService.AddCourseAsync(dto);
            return Ok("Done");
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

        // Student Actions 
        [Authorize(Roles = "Student")]
        [HttpPost("request")]
        public async Task<IActionResult> RequestCourse([FromForm] CoursePurchaseForm form)
        {
            var result = await _purchaseRequestService.CreateCourseRequestAsync(
                new CreateCoursePurchaseDto
                {
                    CoursePublicId = form.CoursePublicId,
                    PriceImg = form.PriceImg is null
                        ? null
                        : new FormFileAdapter(form.PriceImg)
                });

            return Ok(result);
        }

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
