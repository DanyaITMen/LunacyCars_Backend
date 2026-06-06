using System.Net;
using System.Text.Json;

namespace LunacyCars.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // Йдемо далі по ланцюжку запиту
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Виникла непередбачена помилка");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var response = new
            {
                StatusCode = context.Response.StatusCode,
                Message = "На сервері сталася помилка. Спробуйте пізніше.",
                Detailed = exception.Message // Можна прибрати для Production версії
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}