
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Modrsina.Application.Interface;
using Modrsina.Infrastructure.Services;

namespace Modrsina.Filters
{
    public class DeletedUserFilter : IAsyncActionFilter
    {
        private readonly IUserAccessService _userAccessService;
        private readonly IJwtTokenService _jwtTokenService;

        public DeletedUserFilter(IUserAccessService userAccessService,IJwtTokenService jwtTokenService )
        {
            _jwtTokenService = jwtTokenService;
            _userAccessService = userAccessService;
        }

        public async Task OnActionExecutionAsync(
            ActionExecutingContext context,
            ActionExecutionDelegate next)
        {
            if (context.HttpContext.User?.Identity?.IsAuthenticated != true)
            {
                await next();
                return;
            }

            int userId = _jwtTokenService.GetIdByJwt();

            bool isDeleted = await _userAccessService.IsDeletedAsync(userId);

            if (isDeleted)
            {
                context.Result = new ObjectResult(new
                {
                    Message = "Your account has been deleted."
                })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };

                return;
            }

            await next();
        }
    }
}
