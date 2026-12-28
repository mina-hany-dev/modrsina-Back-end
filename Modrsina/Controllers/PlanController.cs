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
    public class PlanController(IPurchaseRequestService planRequestService) : ControllerBase
    {
        private readonly IPurchaseRequestService _purchaseRequestService = planRequestService;

        // Admin Actions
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
