using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdditionController(IAdditionService additionService) : ControllerBase
    {
        private readonly IAdditionService _additionService = additionService;

        // Admin Actions
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateAddition([FromBody] AddAdditionDto dto)
        {
            var result = await _additionService.CreateAsync(dto);
            return Ok(result);
        }
    }
}
