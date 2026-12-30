using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.Interface;
using Microsoft.AspNetCore.RateLimiting;
using Modrsina.Application.DTOs;
namespace Modrsina.Controllers
{
    public class UserController(IStudentService studentService) : Controller
    {
        private readonly IStudentService _studentService = studentService ;
        [Authorize(Roles = "Student")]
        [HttpPost("join/{code}")]
        public async Task<IActionResult> JoinStudent(string code)
        {
            var result = await _studentService.JoinStudent(code);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
        [Authorize(Roles = "Student")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [HttpGet("api/student/teachers")]
        public async Task<IActionResult> GetMyTeachers()
        {
            var teachers = await _studentService.GetMyTeachersAsync();
            return Ok(teachers);
        }
        [Authorize(Roles = "Student")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [EnableRateLimiting("password")]
        [HttpPost("api/student/password")]
        public async Task<IActionResult> ChangeMyPassword([FromBody] ChangePasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _studentService.ChangeMyPasswordAsync(dto);
            return NoContent();
        }
        [Authorize(Roles = "Student")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [EnableRateLimiting("password")]
        [HttpPatch("api/student/me")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateStudentProfileDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _studentService.UpdateMyProfileAsync(dto);
            return NoContent();
        }
        [Authorize(Roles = "Student")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [EnableRateLimiting("password")]
        [HttpDelete("api/student/me")]
        public async Task<IActionResult> DeleteMyAccount([FromBody] DeleteAccountDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _studentService.DeleteMyAccountAsync(dto);
            Response.Cookies.Delete("refreshToken");

            return NoContent();
        }
        [Authorize(Roles = "Student")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [EnableRateLimiting("password")]
        [HttpDelete("api/student/teachers/{teacherPublicId:guid}")]
        public async Task<IActionResult> RemoveMyTeacher(
        Guid teacherPublicId,
        [FromBody] RemoveTeacherDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _studentService.RemoveMyTeacherAsync(teacherPublicId, dto);
            return NoContent();
        }
        //[Authorize(Roles = "Teacher")]
        //[HttpPost("/join/{code}")]
        //public async Task<IActionResult> JoinAffliate(string code)
        //{
        //    return Ok();
        //}
    }
}
