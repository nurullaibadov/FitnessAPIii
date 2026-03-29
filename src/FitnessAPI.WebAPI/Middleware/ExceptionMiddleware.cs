using System.Net;
using System.Text.Json;
using FitnessAPI.Domain.Common;

namespace FitnessAPI.WebAPI.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IWebHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IWebHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            UnauthorizedAccessException => new
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.Unauthorized,
                Message = "Unauthorized access.",
                Errors = new List<string>()
            },
            KeyNotFoundException => new
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.NotFound,
                Message = exception.Message,
                Errors = new List<string>()
            },
            ArgumentException => new
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = exception.Message,
                Errors = new List<string>()
            },
            _ => new
            {
                Success = false,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Message = _env.IsDevelopment() ? exception.Message : "An internal server error occurred.",
                Errors = _env.IsDevelopment()
                    ? new List<string> { exception.StackTrace ?? string.Empty }
                    : new List<string>()
            }
        };

        context.Response.StatusCode = response.StatusCode;

        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, options));
    }
}

public static class ExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionMiddleware(this IApplicationBuilder app)
        => app.UseMiddleware<ExceptionMiddleware>();
}
