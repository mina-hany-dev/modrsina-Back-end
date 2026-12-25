using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Modrsina.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlanController : ControllerBase
    {
        // Admin Actions
        [HttpPost("/Approve/{RequestId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveBuyRequest(int RequestId)
        {
            return Ok();
        }
        // Teacher Actions
        [HttpPost("/Request")]
        [Authorize(Roles = "Teacher")]
        public async Task<IActionResult> BuyRequest()
        {
            return Ok();
        }
    }
}
