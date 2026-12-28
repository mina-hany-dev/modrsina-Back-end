using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseCodeController(ICodeCourseService codeCourseService) : ControllerBase
    {
        private readonly ICodeCourseService _codeCourseService = codeCourseService;

        // Teacher Actions
        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public async Task<IActionResult> CreateCodes([FromBody] CreateCourseCodesDto dto)
        {
            var result = await _codeCourseService.CreateAsync(dto);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpGet("{coursePublicId:guid}")]
        public async Task<IActionResult> GetCodes(Guid coursePublicId)
        {
            var result = await _codeCourseService.GetByCourseAsync(coursePublicId);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut("{id:int}/deactivate")]
        public async Task<IActionResult> DeactivateCode(int id)
        {
            var result = await _codeCourseService.DeactivateAsync(id);
            return Ok(result);
        }

        // Student Action
        [Authorize(Roles = "Student")]
        [HttpPost("redeem/{code}")]
        public async Task<IActionResult> RedeemCode(string code)
        {
            var result = await _codeCourseService.RedeemAsync(code);
            return Ok(result);
        }
    }
}
