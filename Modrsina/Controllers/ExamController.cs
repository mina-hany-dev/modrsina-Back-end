using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExamController(IExamService examService) : ControllerBase
    {
        private readonly IExamService _examService = examService;

        [HttpPost("add-exam")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> AddExam([FromBody] AddExamDto dto)
        {
            await _examService.AddAsync(dto);
            return Ok("Created");
        }

        [HttpGet("get-exam")]
        [Authorize]
        public async Task<IActionResult> GetExam(int ExamId)
        {
            return Ok();
        }
    }
}
