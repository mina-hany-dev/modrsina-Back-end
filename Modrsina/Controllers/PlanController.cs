using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Adapters;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanController(IPlanRequestService planRequestService) : ControllerBase
    {
        private readonly IPlanRequestService _planRequestService = planRequestService;

        // Admin Actions
        [HttpPost("/Approve/{RequestId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveBuyRequest(int RequestId)
        {
            var result = await _planRequestService.ApproveAsync(RequestId);
            return Ok(result);
        }

        [HttpGet("/Request/pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var result = await _planRequestService.GetPendingAsync();
            return Ok(result);
        }

        // Teacher Actions
        [HttpPost("/Request")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> BuyRequest(
            [FromForm] int PlanId,
            [FromForm] IFormFile? PriceImg)
        {
            var result = await _planRequestService.CreateAsync(new CreatePlanRequestDto
            {
                PlanId = PlanId,
                PriceImg = PriceImg is null ? null : new FormFileAdapter(PriceImg)
            });

            return Ok(result);
        }
    }
}
