using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using PaymentSystem.Application.Common.Exceptions;
using PaymentSystem.Application.Common.Models;
using System.Collections.Concurrent;

[AttributeUsage(AttributeTargets.Method)]
internal sealed class IdempotentAttribute : Attribute, IAsyncActionFilter
{
    private static readonly ConcurrentDictionary<string, string> _processedRequests = new();

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        // Parse the Idempotence-Key header from the request
        if (!context.HttpContext.Request.Headers.TryGetValue(
                "ReferenceId", out StringValues idempotenceKeyValue))
        {
            //context.Result = new BadRequestObjectResult("Invalid or missing ReferenceId header");
            throw new BadRequestException(new ErrorResponseDto("Invalid or missing ReferenceId header"));
            //return;
        }

        // Check if key already used
        if (_processedRequests.ContainsKey(idempotenceKeyValue!))
        {
           throw new BadRequestException(new ErrorResponseDto("Duplicate request with the same ReferenceId"));
        }

        // Process the request
        _processedRequests[idempotenceKeyValue!] = idempotenceKeyValue!;
        await next();
    }
}