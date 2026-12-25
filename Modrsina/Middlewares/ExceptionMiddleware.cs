
using System.Text.Json;
using Modrsina.Application.Exceptions;

namespace Modrsina.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted)
                throw;

            _logger.LogError(
                ex,
                "An unhandled exception occurred.");

            context.Response.Clear();
            context.Response.ContentType = "application/json";

            var statusCode = ex is AppException appException
                ? appException.StatusCode
                : StatusCodes.Status500InternalServerError;

            context.Response.StatusCode = statusCode;

            var response = new
            {
                statusCode,
                message = ex is AppException
                    ? ex.Message
                    : "An unexpected error occurred.",
                details = _environment.IsDevelopment()
                    && ex is not AppException
                        ? ex.Message.ToString()
                        : null
            };

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response));
        }
    }
}
