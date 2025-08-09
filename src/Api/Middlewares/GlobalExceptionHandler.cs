using System.Net;
using System.Text.Json;
using Payment.Application.Shared.Exceptions;

namespace Payment.Api.Middlewares
{
    public class GlobalExceptionHandler(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            HttpStatusCode statusCode = HttpStatusCode.InternalServerError;
            string title = "An unexpected error occurred.";
            string? message = exception.Message;

            if (exception is PaymentApiException paymentApiException)
            {
                statusCode = paymentApiException.StatusCode;
                title = paymentApiException.Title;
                message = paymentApiException.Message;
            }

            string? result = JsonSerializer.Serialize(new { title, message });
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            return context.Response.WriteAsync(result);
        }
    }
}
