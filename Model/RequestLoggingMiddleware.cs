namespace WebAPI_DI.Model
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        // Constructor: receives the next delegate in the pipeline
        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        // This method is called for every HTTP request
        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine($"➡️ Request: {context.Request.Method} {context.Request.Path}");

            // Call the next middleware in the pipeline
            await _next(context);

            Console.WriteLine($"⬅️ Response: {context.Response.StatusCode}");
        }
    }

    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogging(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLoggingMiddleware>();
        }
    }
}
