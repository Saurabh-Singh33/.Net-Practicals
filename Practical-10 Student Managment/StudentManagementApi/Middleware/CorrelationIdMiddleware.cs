namespace StudentManagementApi.Middleware;

/// <summary>
/// Custom Middleware that ensures every request has a unique Correlation ID.
/// If the incoming request has 'X-Correlation-Id', it is preserved; otherwise a new GUID is generated.
/// The ID is added to HttpContext.Items and the response headers.
/// </summary>
public class CorrelationIdMiddleware
{
    private const string CorrelationIdHeader = "X-Correlation-Id";
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string correlationId;

        if (context.Request.Headers.TryGetValue(CorrelationIdHeader, out var existingId) && !string.IsNullOrWhiteSpace(existingId))
        {
            correlationId = existingId.ToString();
        }
        else
        {
            correlationId = Guid.NewGuid().ToString("N");
        }

        context.Items["CorrelationId"] = correlationId;

        context.Response.OnStarting(() =>
        {
            if (!context.Response.Headers.ContainsKey(CorrelationIdHeader))
            {
                context.Response.Headers[CorrelationIdHeader] = correlationId;
            }
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
