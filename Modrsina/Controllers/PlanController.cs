using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Adapters;
using Modrsina.Application.DTOs;
using Modrsina.Application.Interface;
using Modrsina.Models;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanController(
        IPurchaseRequestService planRequestService,
        IPlanService planService) : ControllerBase
    {
        private readonly IPurchaseRequestService _purchaseRequestService = planRequestService;
        private readonly IPlanService _planService = planService;

        // Admin Actions
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPlans()
        {
            var result = await _planService.GetAllAsync();
            return Ok(result);
        }

        [HttpPost("plan")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreatePlan([FromBody] AddPlanDto dto)
        {
            var result = await _planService.CreateAsync(dto);
            return Ok(result);
        }

        [HttpPut("plan")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePlan([FromBody] UpdatePlanDto dto)
        {
            var result = await _planService.UpdateAsync(dto);
            return Ok(result);
        }

        [HttpDelete("plan/{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePlan(int id)
        {
            await _planService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("/Approve/{RequestId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveBuyRequest(int RequestId)
        {
            var result = await _purchaseRequestService.ApproveAsync(RequestId);
            return Ok(result);
        }

        [HttpGet("/Request/pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPendingRequests()
        {
            var result = await _purchaseRequestService.GetPendingAsync();
            return Ok(result);
        }

        [HttpPost("/Reject/{RequestId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RejectBuyRequest(int RequestId)
        {
            var result = await _purchaseRequestService.RejectAsync(RequestId);
            return Ok(result);
        }

        // Teacher Actions
        [HttpPost("/Request")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> BuyRequest([FromForm] CreatePlanRequestForm form)
        {
            var result = await _purchaseRequestService.CreatePlanRequestAsync(new CreatePlanRequestDto
            {
                PlanId = form.PlanId,
                PriceImg = form.PriceImg is null
                    ? null
                    : new FormFileAdapter(form.PriceImg)
            });

            return Ok(result);
        }

        [HttpPost("/Request/addition")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> BuyAdditionRequest([FromForm] CreateAdditionRequestForm form)
        {
            var result = await _purchaseRequestService.CreateAdditionRequestAsync(new CreateAdditionRequestDto
            {
                AdditionId = form.AdditionId,
                PriceImg = form.PriceImg is null
                    ? null
                    : new FormFileAdapter(form.PriceImg)
            });

            return Ok(result);
        }
    }
}
