using System.Net;
using System.Text.Json;
using dms.Api.DTOs.Common;
using dms.Domain.Exceptions;

namespace dms.Api.Middleware
{
    public class ExceptionsMiddlewareHandler
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionsMiddlewareHandler> _logger;

        public ExceptionsMiddlewareHandler(RequestDelegate next, ILogger<ExceptionsMiddlewareHandler> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleException(context, ex);
            }
        }

        private Task HandleException(HttpContext context, Exception exception)
        {
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            string message;

            switch (exception)
            {
                case DomainException domainException:
                    statusCode = HttpStatusCode.BadRequest;
                    message = domainException.Error.Message;
                    break;

                case UnauthorizedAccessException:
                    statusCode = HttpStatusCode.Unauthorized;
                    message = "Unauthorized access";
                    break;

                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    message = "Resource not found";
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    message = "An internal server error occurred";
                    _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);
                    break;
            }

            context.Response.StatusCode = (int)statusCode;

            var response = ApiResponse<object>.FailureResponse(message);
            var result = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            return context.Response.WriteAsync(result);
        }
    }

    public static class ExceptionsMiddlewareHandlerExtensions
    {
        public static IApplicationBuilder UseExceptionsHandler(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionsMiddlewareHandler>();
        }
    }
}
