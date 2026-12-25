using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.Interface;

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
        //[Authorize(Roles = "Teacher")]
        //[HttpPost("/join/{code}")]
        //public async Task<IActionResult> JoinAffliate(string code)
        //{
        //    return Ok();
        //}
    }
}
