using Microsoft.AspNetCore.Http.Extensions;

namespace ApiGateway.Middlewares;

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
        _logger.LogInformation("Handling request: {Method} {Path}", context.Request.Method, context.Request.Path);

        try
        {
            await _next(context);
            _logger.LogInformation("Request handled successfully: {Method} {Path} {url}", context.Request.Method, context.Request.Path, context.Request.GetDisplayUrl());
            
        }catch(Exception ex)
        {
            _logger.LogError(ex, "Request handling failed: {Method} {Path} {url}", context.Request.Method, context.Request.Path, context.Request.GetDisplayUrl());
        }
        finally
        {
            _logger.LogInformation("Request finished: {Method} {Path} {url}", context.Request.Method, context.Request.Path, context.Request.GetDisplayUrl());
        }
    }

}
