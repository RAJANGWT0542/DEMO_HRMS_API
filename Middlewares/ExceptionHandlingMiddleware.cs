using System.Net;
using System.Text.Json;

namespace HRManagement.API.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private static readonly log4net.ILog _logger = log4net.LogManager.GetLogger(typeof(ExceptionHandlingMiddleware));

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Request.EnableBuffering();
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            string payload = string.Empty;

            try
            {
                context.Request.Body.Position = 0;
                using (var reader = new StreamReader(context.Request.Body, leaveOpen: true))
                {
                    payload = await reader.ReadToEndAsync();
                }
                context.Request.Body.Position = 0;
            }
            catch (Exception readEx)
            {
                payload = $"[Could not read payload: {readEx.Message}]";
            }

            var requestUrl = $"{context.Request.Method} {context.Request.Path}{context.Request.QueryString}";
            
            _logger.Error($"Request Url: {requestUrl} \r\nPayload: {payload} \r\nException: ", exception);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var baseException = exception.GetBaseException();

            var response = new
            {
                error = "An unexpected error occurred.",
                details = baseException?.Message ?? exception.Message
            };

            var jsonResponse = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(jsonResponse);
        }
    }
}
