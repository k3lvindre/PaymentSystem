using System.Collections.Concurrent;

namespace PaymentSystem.Api.Middlewares
{
    /// <summary>
    /// THe pipeline current behavior is calling middleware twice so we instead use the attribute IdempotentAttribute 
    /// </summary>
    public class IdempotencyMiddleware() : IMiddleware
    {
        private static readonly ConcurrentDictionary<string, string> _processedRequests = new();

        public virtual async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            // Only apply to POST requests
            if (context.Request.Method != HttpMethods.Post)
            {
                await next(context);
                return;
            }

            // Extract the header
            if (!context.Request.Headers.TryGetValue("ReferenceId", out var key))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Missing ReferenceId header");
                return;
            }

            // Check if key already used
            if (_processedRequests.ContainsKey(key!))
            {
                context.Response.StatusCode = 409; // Conflict
                await context.Response.WriteAsync("Duplicate request detected");
                return;
            }

            // Process the request
            _processedRequests[key!] = context.TraceIdentifier;
            await next(context);
        }
    }
}
