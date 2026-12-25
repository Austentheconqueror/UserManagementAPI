using System.Diagnostics;
using Microsoft.AspNetCore.Routing;

namespace UserManagementAPI.Middleware;

// Logs method, route pattern, status, duration and trace ID, without bodies or query values.
public sealed class RequestLoggingMiddleware(RequestDelegate next,
    ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var timer = Stopwatch.StartNew();

        try
        {
            await next(context);
        }
        finally
        {
            timer.Stop();
            var route = (context.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText
                ?? "(unmatched)";
            logger.LogInformation(
                "{Method} {Route} responded {StatusCode} in {ElapsedMs:F2} ms; TraceId={TraceId}",
                context.Request.Method, route, context.Response.StatusCode,
                timer.Elapsed.TotalMilliseconds, context.TraceIdentifier);
        }
    }
}
