using System.Net;

namespace Payment.Config.Middlewares
{
    public class KeyGuardHandler(RequestDelegate next)
    {
        private readonly RequestDelegate _next = next;
        private const string API_KEY_HEADER_NAME = "X-API-KEY";

        public async Task InvokeAsync(HttpContext context)
        {
            LoadEnv enviroments = context.RequestServices.GetRequiredService<LoadEnv>();
            if (!context.Request.Headers.TryGetValue(API_KEY_HEADER_NAME, out var extractedApiKey))
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                await context.Response.WriteAsync("API Key not sent.");
                return;
            }

            if (enviroments.PaymentApiKey != extractedApiKey)
            {
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                await context.Response.WriteAsync("Invalid API Key.");
                return;
            }

            await _next(context);
        }
    }
}