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
        [HttpGet]
        public async Task<IActionResult> GetAdditions()
        {
            var result = await _additionService.GetAllAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateAddition([FromBody] AddAdditionDto dto)
        {
            var result = await _additionService.CreateAsync(dto);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateAddition([FromBody] UpdateAdditionDto dto)
        {
            var result = await _additionService.UpdateAsync(dto);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAddition(int id)
        {
            await _additionService.DeleteAsync(id);
            return NoContent();
        }
    }
}
