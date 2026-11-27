using System.Diagnostics;

namespace StudentManagementApi.Middleware;

/// <summary>
/// Custom Middleware to log every incoming HTTP request and outgoing response
/// along with method, path, query string, status code, and execution time in milliseconds.
/// </summary>
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var method = context.Request.Method;
        var path = context.Request.Path;
        var queryString = context.Request.QueryString.HasValue ? context.Request.QueryString.Value : string.Empty;

        _logger.LogInformation("--> [HTTP IN] {Method} {Path}{QueryString}", method, path, queryString);

        // Add header to response when it starts
        context.Response.OnStarting(() =>
        {
            stopwatch.Stop();
            var elapsedMs = stopwatch.ElapsedMilliseconds;
            if (!context.Response.Headers.ContainsKey("X-Response-Time-Ms"))
            {
                context.Response.Headers["X-Response-Time-Ms"] = elapsedMs.ToString();
            }
            return Task.CompletedTask;
        });

        try
        {
            await _next(context);
        }
        finally
        {
            if (stopwatch.IsRunning)
            {
                stopwatch.Stop();
            }

            var statusCode = context.Response.StatusCode;
            _logger.LogInformation(
                "<-- [HTTP OUT] {Method} {Path} responded {StatusCode} in {Elapsed}ms",
                method,
                path,
                statusCode,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
