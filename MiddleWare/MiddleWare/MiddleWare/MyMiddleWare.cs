
namespace MiddleWare.MiddleWare
{
    public class MyMiddleWare : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("This is my Custom MiddleWare\n\n");
            await next(context);
            await context.Response.WriteAsync("This is my Custom MiddleWare\n\n");
        }
    }

    public static class CustomMiddleWareExtensionMethod
    {
        public static IApplicationBuilder MyMiddleWare(this IApplicationBuilder app)
        {
            return app.UseMiddleware<MyMiddleWare>();
        }
    }
}
