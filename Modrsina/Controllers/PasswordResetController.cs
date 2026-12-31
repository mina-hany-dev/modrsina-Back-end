using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasswordResetController(
        IPasswordResetService passwordResetService) : ControllerBase
    {
        private readonly IPasswordResetService _passwordResetService = passwordResetService;

        [Authorize(Roles = "Admin")]
        [HttpPost("teacher/{publicId:guid}")]
        public async Task<IActionResult> IssueTemporaryPassword(Guid publicId)
        {
            var result = await _passwordResetService
                .IssueTemporaryPasswordAsync(publicId);

            return Ok(result);
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm([FromBody] ConfirmPasswordResetDto dto)
        {
            await _passwordResetService.ConfirmAsync(dto);

            return NoContent();
        }
    }
}
