using MiddleWare;
using  MiddleWare.MiddleWare;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<MyMiddleWare>();
var app = builder.Build();

app.Use(async(HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Hello from Server");
    await next(context);
});

app.Use(async(HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("\n\n");
    await next(context);
});

//app.UseMiddleware<MyMiddleWare>();
//app.MyMiddleWare();
app.UseMyMiddleware();

app.UseWhen(context => context.Request.Query.ContainsKey("IsAuthorized"),
    app =>
    {
        app.Use(async(context, next) =>
        {
            await context.Response.WriteAsync("last Middleware\n\n");
            await next(context);
        });
    });
    

app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("Hello from me\n\n");
});

app.Run();
