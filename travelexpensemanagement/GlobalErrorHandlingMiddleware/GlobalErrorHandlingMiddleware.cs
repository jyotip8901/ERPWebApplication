using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;
using travelexpensemanagement.LogService;

namespace travelexpensemanagement.GlobalErrorHandlingMiddleware
{
    public class GlobalErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ErrorLoggerService _errorLogger;

        public GlobalErrorHandlingMiddleware(RequestDelegate next, ErrorLoggerService errorLogger)
        {
            _next = next;
            _errorLogger = errorLogger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _errorLogger.LogError(ex, "GlobalErrorHandlingMiddleware");
                context.Response.Clear();
                context.Response.StatusCode = 500;
                context.Response.ContentType = "text/html";
                // Redirect to error page
                context.Response.Redirect("/AccessedError/Index");
            }
        }
    }
}
