using Invoices.Core.Exceptions;

namespace Invoices.API.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DomainException ex)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                // ✅ في الـ Development نبعت التفاصيل، في الـ Production نبعت رسالة عامة بس
                var response = _env.IsDevelopment()
                    ? new { message = ex.Message }
                    : new { message = "حدث خطأ غير متوقع، يرجى المحاولة مرة أخرى لاحقاً" };

                await context.Response.WriteAsJsonAsync(response);
            }
        }
    }
}
