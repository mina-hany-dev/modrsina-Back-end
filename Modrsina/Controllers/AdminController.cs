using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController(IAdminService adminService) : ControllerBase
    {
        private readonly IAdminService _adminService = adminService;

        [Authorize(Roles = "Admin")]
        [HttpGet("me")]
        public async Task<IActionResult> GetMe()
        {
            var result = await _adminService.GetMeAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateAdmin([FromBody] CreateAdminDto dto)
        {
            var result = await _adminService.CreateAsync(dto);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("me/credentials")]
        public async Task<IActionResult> ChangeCredentials(
            [FromBody] ChangeAdminCredentialsDto dto)
        {
            var result = await _adminService.ChangeCredentialsAsync(dto);
            return Ok(result);
        }
    }
}
