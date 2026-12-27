using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionController(IExamService examService) : ControllerBase
    {
        private readonly IExamService _examService = examService;
        [Authorize(Roles = "Teacher")]
        [HttpPost("add-question")]
        public async Task<IActionResult> CreateQuestion(QuestionRequest questionRequest)
        {
            await _examService.AddQuestionToExam(questionRequest);
            return Ok("Done");
        }
    }
}
