using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Logging;

namespace Infrastructure.BookStore.Integration.Middleware;

/// <summary>
/// Middleware para logging de operações com resiliência
/// </summary>
public class ResilienceLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ResilienceLoggingMiddleware> _logger;

    public ResilienceLoggingMiddleware(RequestDelegate next, ILogger<ResilienceLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        var requestId = Guid.NewGuid().ToString("N")[..8];
        
        _logger.LogInformation("🚀 Request {RequestId} started: {Method} {Path}", 
            requestId, context.Request.Method, context.Request.Path);

        try
        {
            await _next(context);
            
            stopwatch.Stop();
            _logger.LogInformation("✅ Request {RequestId} completed in {Duration}ms with status {StatusCode}", 
                requestId, stopwatch.ElapsedMilliseconds, context.Response.StatusCode);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, "❌ Request {RequestId} failed after {Duration}ms: {Error}", 
                requestId, stopwatch.ElapsedMilliseconds, ex.Message);
            
            // Retorna 500 em caso de erro não tratado
            context.Response.StatusCode = 500;
            await context.Response.WriteAsync("Internal Server Error - Check logs for details");
        }
    }
}

/// <summary>
/// Extension method para facilitar o uso do middleware
/// </summary>
public static class ResilienceLoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseResilienceLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ResilienceLoggingMiddleware>();
    }
}
