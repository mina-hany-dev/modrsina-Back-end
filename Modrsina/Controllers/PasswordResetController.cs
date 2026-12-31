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

        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm([FromBody] ConfirmPasswordResetDto dto)
        {
            await _passwordResetService.ConfirmAsync(dto);

            return NoContent();
        }
    }
}
