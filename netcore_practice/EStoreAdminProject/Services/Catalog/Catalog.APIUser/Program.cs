using Catalog.Application;
using Catalog.Core.ServiceContracts;
using Catalog.Infrastructure;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

//Adding a swagger service to the project
//here addendpointsapiexplorer is used to generate metadata for the API endpoints
//(means collect all controller action method metadata and give to swaggergen),
//and swaggergen is used to generate the Swagger documentation
//(that metadata changed into ui with the help of swaggerui) based on that metadata.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.RegisterServices();

builder.Services.Add(new ServiceDescriptor(typeof(IBrandService), typeof(BrandService), ServiceLifetime.Transient));

//craete a blob account then uncomment it 
//builder.Services.Add(new ServiceDescriptor(
//    typeof(IAzureBlobService),
//    typeof(AzureBlobService),
//    ServiceLifetime.Transient
//    ));

string connectionString = builder.Configuration.GetConnectionString("EstoreAdminDb");

//IOC of BrandRepository
builder.Services.AddDbContext<BrandRepository>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddDbContext<TypeRepository>(options =>
{
    options.UseSqlServer(connectionString);
});

builder.Services.AddDbContext<ProductRepository>(options =>
{
    options.UseSqlServer(connectionString);
});

var app = builder.Build();


//Enable Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseRouting();


app.MapControllers();

app.Run();
