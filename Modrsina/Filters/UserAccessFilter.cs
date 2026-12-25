using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Modrsina.Application.Interface;

public class UserAccessFilter : IAsyncActionFilter
{
    private readonly IUserAccessService _teacherAccessService;
    private readonly IJwtTokenService _jwtTokenService;

    public UserAccessFilter(
        IUserAccessService teacherAccessService,
        IJwtTokenService jwtTokenService)
    {
        _teacherAccessService = teacherAccessService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        int teacherId = _jwtTokenService.GetIdByJwt();

        bool canAccess = await _teacherAccessService
            .CanAccessAsync(teacherId);

        if (!canAccess)
        {
            context.Result = new ObjectResult(new
            {
                Message = "Your account is blocked or access is restricted."
            })
            {
                StatusCode = StatusCodes.Status403Forbidden
            };

            return;
        }

        await next();
    }
}