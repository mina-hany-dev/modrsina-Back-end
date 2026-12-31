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
            var result = await _examService.AddAsync(dto);
            return Ok(result);
        }

        [HttpGet("course/{coursePublicId:guid}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetCourseExams(Guid coursePublicId)
        {
            var result = await _examService.GetCourseExamsAsync(coursePublicId);
            return Ok(result);
        }

        [HttpGet("{publicId:guid}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetExamDetails(Guid publicId)
        {
            var result = await _examService.GetExamDetailsAsync(publicId);
            return Ok(result);
        }

        [HttpPut]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> UpdateExam([FromBody] UpdateExamDto dto)
        {
            var result = await _examService.UpdateAsync(dto);
            return Ok(result);
        }

        [HttpPut("active")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> SetExamActive([FromBody] SetExamActiveDto dto)
        {
            var result = await _examService.SetActiveAsync(dto);
            return Ok(result);
        }

        [HttpDelete("{publicId:guid}")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> DeleteExam(Guid publicId)
        {
            await _examService.DeleteAsync(publicId);
            return NoContent();
        }

        [HttpGet("{publicId:guid}/results")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> GetResults(Guid publicId)
        {
            var result = await _examService.GetResultsAsync(publicId);
            return Ok(result);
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
