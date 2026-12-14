using Basket.Application;
using Basket.Core.Repositories;
using Basket.Infrastructure;
using Basket.Infrastructure.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<CacheSettings>(builder.Configuration.GetSection("CacheSettings"));

builder.Services.AddScoped<IBasketRepository, BasketRepository>();

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration.
    GetSection("CacheSettings").GetValue<String>("ConnectionString");
    
});

//Adding a swagger service to the project
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.RegisterServices();

var app = builder.Build();

//Enable Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MyBasket API V1");
    //make the swagger ui available at the root of the application
    c.RoutePrefix = string.Empty;
});


//app.UseSwaggerUI();

app.UseRouting();
app.MapControllers();

//app.MapGet("/", () => "Hello World!");

app.Run();
