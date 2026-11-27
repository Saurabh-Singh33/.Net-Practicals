using System.Net;
using System.Text.Json;

namespace StudentManagementApi.Middleware;

/// <summary>
/// Custom Middleware for centralized global exception handling across the entire request pipeline.
/// Catches unhandled exceptions, logs them with correlation ID, and returns a uniform JSON response.
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger, IHostEnvironment env)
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
            _logger.LogError(ex, "An unhandled exception occurred during request execution: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var correlationId = context.Items.TryGetValue("CorrelationId", out var id) 
            ? id?.ToString() 
            : context.TraceIdentifier;

        var errorResponse = new
        {
            statusCode = context.Response.StatusCode,
            message = "An unexpected error occurred while processing your request.",
            correlationId,
            error = _env.IsDevelopment() ? exception.Message : "Internal Server Error",
            stackTrace = _env.IsDevelopment() ? exception.StackTrace : null,
            timestamp = DateTime.UtcNow
        };

        var json = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        });

        await context.Response.WriteAsync(json);
    }
}
