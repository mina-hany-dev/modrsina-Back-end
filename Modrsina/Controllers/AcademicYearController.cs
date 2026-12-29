using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AcademicYearController(IAcademicYearService academicYearService) : ControllerBase
    {
        private readonly IAcademicYearService _academicYearService = academicYearService;

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> GetAllAcademicYears()
        {
            var result = await _academicYearService.GetAllAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateAcademicYear([FromBody] CreateAcademicYearDto dto)
        {
            var result = await _academicYearService.CreateAsync(dto);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAcademicYear(int id, [FromBody] UpdateAcademicYearDto dto)
        {
            var result = await _academicYearService.UpdateAsync(id, dto);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAcademicYear(int id)
        {
            await _academicYearService.DeleteAsync(id);
            return Ok("Deleted");
        }
    }
}
