var builder = WebApplication.CreateBuilder(args);

//Add services to the container for the controllers
builder.Services.AddControllers();

var app = builder.Build();

//Configure the HTTP request Pipeline.
app.UseRouting();

//Map the controllers to the endpoints
app.MapControllers();

//app.MapGet("/", () => "Hello World!");

//app.MapGet("Home", async(HttpContext context) =>
//{
//    await context.Response.WriteAsync("Welcome to Routing Concept");
//});

//app.MapGet("About", async (HttpContext context) =>
//{
//    await context.Response.WriteAsync("Welcome to About page");
//});

//app.MapGet("/", async (HttpContext context) =>
//{
//    await context.Response.WriteAsync("Welcome to default page");
//});
//app.MapFallback(async (HttpContext context) =>
//{
//    await context.Response.WriteAsync("Page not Found");
//});

app.Run();
