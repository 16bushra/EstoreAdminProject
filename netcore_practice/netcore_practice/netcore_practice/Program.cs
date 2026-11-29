using netcore_practice.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// need to configure all your class services here, for example, if you have a class called "MyService

builder.Services.AddTransient<MySecondMiddleware>(); //object creation for middleware before build method only
builder.Services.AddTransient<MyThirdMiddleware>(); //object creation for middleware before build method only

var app = builder.Build();

//define a Middle Ware

//app.MapGet("/", () => "Hello World!");
app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Welcome to Bushra's world\n");
    await next(context);//this will call the next middleware in the pipeline
});

app.UseMyFirstMiddleware();
app.UseMiddleware<MySecondMiddleware>();
app.UseMiddleware<MyThirdMiddleware>();

app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Hello World\n");
    await next(context);//this will call the next middleware in the pipeline
});
app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("Welcome to ASP.NET Core");
});

app.Run();
