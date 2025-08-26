using Microsoft.Extensions.Resilience;
using Polly;
using System.Net;

namespace Infrastructure.BookStore.Integration.Handlers;

/// <summary>
/// Handler de resiliência para operações HTTP e de banco de dados
/// Implementa padrões de retry, circuit breaker e timeout
/// </summary>
public static class ResilienceHandler
{
    /// <summary>
    /// Política de retry para APIs externas (Google Books)
    /// </summary>
    public static ResiliencePipeline<HttpResponseMessage> GetHttpRetryPolicy()
    {
        return new ResiliencePipelineBuilder<HttpResponseMessage>()
            .AddRetry(new()
            {
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .Handle<TaskCanceledException>()
                    .HandleResult(response => !response.IsSuccessStatusCode && 
                                           response.StatusCode != HttpStatusCode.NotFound),
                Delay = TimeSpan.FromSeconds(2),
                MaxRetryAttempts = 3,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                OnRetry = args =>
                {
                    Console.WriteLine($"🔄 Retry attempt {args.AttemptNumber} for HTTP request");
                    return ValueTask.CompletedTask;
                }
            })
            .AddCircuitBreaker(new()
            {
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .HandleResult(response => response.StatusCode == HttpStatusCode.InternalServerError ||
                                           response.StatusCode == HttpStatusCode.BadGateway ||
                                           response.StatusCode == HttpStatusCode.ServiceUnavailable),
                FailureRatio = 0.5,
                MinimumThroughput = 3,
                BreakDuration = TimeSpan.FromSeconds(30),
                OnOpened = args =>
                {
                    Console.WriteLine("🚨 Circuit breaker OPENED - API calls blocked");
                    return ValueTask.CompletedTask;
                },
                OnClosed = args =>
                {
                    Console.WriteLine("✅ Circuit breaker CLOSED - API calls resumed");
                    return ValueTask.CompletedTask;
                },
                OnHalfOpened = args =>
                {
                    Console.WriteLine("🔶 Circuit breaker HALF-OPENED - Testing API");
                    return ValueTask.CompletedTask;
                }
            })
            .AddTimeout(TimeSpan.FromSeconds(30))
            .Build();
    }

    /// <summary>
    /// Política de retry para operações de banco de dados
    /// </summary>
    public static ResiliencePipeline GetDatabaseRetryPolicy()
    {
        return new ResiliencePipelineBuilder()
            .AddRetry(new()
            {
                ShouldHandle = new PredicateBuilder()
                    .Handle<InvalidOperationException>()
                    .Handle<TimeoutException>()
                    .Handle<Exception>(ex => ex.Message.Contains("ORA-")),
                Delay = TimeSpan.FromSeconds(1),
                MaxRetryAttempts = 3,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = true,
                OnRetry = args =>
                {
                    Console.WriteLine($"🔄 Database retry attempt {args.AttemptNumber}: {args.Outcome.Exception?.Message}");
                    return ValueTask.CompletedTask;
                }
            })
            .AddTimeout(TimeSpan.FromSeconds(60))
            .Build();
    }

    /// <summary>
    /// Política específica para operações críticas de escrita
    /// </summary>
    public static ResiliencePipeline GetCriticalOperationPolicy()
    {
        return new ResiliencePipelineBuilder()
            .AddRetry(new()
            {
                ShouldHandle = new PredicateBuilder()
                    .Handle<InvalidOperationException>()
                    .Handle<TimeoutException>(),
                Delay = TimeSpan.FromSeconds(1),
                MaxRetryAttempts = 5,
                BackoffType = DelayBackoffType.Linear,
                OnRetry = args =>
                {
                    Console.WriteLine($"🔴 Critical operation retry {args.AttemptNumber}: {args.Outcome.Exception?.Message}");
                    return ValueTask.CompletedTask;
                }
            })
            .AddTimeout(TimeSpan.FromSeconds(120))
            .Build();
    }
}
