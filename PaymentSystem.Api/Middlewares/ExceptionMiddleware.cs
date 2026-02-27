using System.Diagnostics;
using PaymentSystem.Application.Common.Models;
using System.Net;
using System.Text.Json;
using PaymentSystem.Application.Common.Exceptions;

namespace PaymentSystem.Api.Middlewares
{
    public class ExceptionHandlingMiddleware(ILogger<ExceptionHandlingMiddleware> logger) : IMiddleware
    {
        private static readonly JsonSerializerOptions SerializerOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public virtual async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            try
            {
                context.Response.Headers["OperationId"] = Activity.Current!.RootId;
                await next(context);
            }
            catch (BaseException ex)
            {
                await HandleExceptionAsync(context, ex);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// Handled exception will be executed here.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        private static async Task HandleExceptionAsync(HttpContext context, BaseException ex)
        {
            var code = ex switch
            {
                NotFoundException _ => HttpStatusCode.NotFound,
                UnauthorizedException _ => HttpStatusCode.Unauthorized,
                CustomValidationException _ => HttpStatusCode.UnprocessableEntity,
                ForbiddenException _ => HttpStatusCode.Forbidden,
                BadRequestException _ => HttpStatusCode.BadRequest,
                BusinessException _ => HttpStatusCode.InternalServerError,
                _ => HttpStatusCode.InternalServerError
            };

            var result = string.Empty;
            if (!string.IsNullOrEmpty(ex.Message))
            {
                ex.ErrorResponseDto.ReferenceKey = Activity.Current!.RootId!;
                result = JsonSerializer.Serialize(ex.ErrorResponseDto, SerializerOptions);
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;
            await context.Response.WriteAsync(result);
        }

        /// <summary>
        /// Unhandled exception will be executed here.
        /// </summary>
        /// <param name="context"></param>
        /// <param name="ex"></param>
        /// <returns></returns>
        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var errorReferenceKey = Activity.Current!.RootId;
            const string baseMessage = "A unhandled exception has occurred";
            var result = new ErrorResponseDto(baseMessage, errorReferenceKey!);
            var resultString = JsonSerializer.Serialize(result, SerializerOptions);
            logger.LogError(ex, "{BaseMessage}-{ReferenceKey}", baseMessage, result.ReferenceKey);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await context.Response.WriteAsync(resultString);
        }

    }
}
