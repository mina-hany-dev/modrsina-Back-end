using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Modrsina.Application.Interface;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WalletController(IWalletService walletService) : ControllerBase
    {
        private readonly IWalletService _walletService = walletService;

        [Authorize(Roles = "Teacher")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [HttpGet("additions")]
        public async Task<IActionResult> GetAdditions()
        {
            var result = await _walletService.GetAdditionsAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [HttpPost("plan/{planId:int}")]
        public async Task<IActionResult> BuyPlan(int planId)
        {
            var result = await _walletService.BuyPlanAsync(planId);
            return Ok(result);
        }

        [Authorize(Roles = "Teacher")]
        [ServiceFilter(typeof(UserAccessFilter))]
        [HttpPost("addition/{additionId:int}")]
        public async Task<IActionResult> BuyAddition(int additionId)
        {
            var result = await _walletService.BuyAdditionAsync(additionId);
            return Ok(result);
        }
    }
}
