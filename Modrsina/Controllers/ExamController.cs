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
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetExam(int ExamId)
        {
            var result = await _examService.GetExamForStudentAsync(ExamId);
            return Ok(result);
        }

        [HttpPost("{ExamId}/submit")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Submit(
            int ExamId,
            [FromBody] SubmitExamDto dto)
        {
            var result = await _examService.SubmitAsync(ExamId, dto);
            return Ok(result);
        }

        [HttpGet("{ExamId}/attempts")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyAttempts(int ExamId)
        {
            var result = await _examService.GetMyAttemptsAsync(ExamId);
            return Ok(result);
        }

        [HttpGet("attempts/{AttemptId}/review")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> Review(int AttemptId)
        {
            var result = await _examService.GetReviewAsync(AttemptId);
            return Ok(result);
        }
    }
}
