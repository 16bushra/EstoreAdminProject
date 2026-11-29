using CatalogModel.Models;
using CatalogModel.ServiceContracts;
using CatalogRepository;
using CatalogService;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;


var builder = WebApplication.CreateBuilder(args);

/// Register the BrandService with the dependency injection container(Inversion of control - IOC).
builder.Services.Add(new ServiceDescriptor(
    typeof(IBrandService),
    typeof(BrandService),
    ServiceLifetime.Transient
    ));

builder.Services.Add(new ServiceDescriptor(
    typeof(ITypeService),
    typeof(TypeService),
    ServiceLifetime.Transient
    ));
builder.Services.Add(new ServiceDescriptor(
    typeof(IproductService),
    typeof(ProductService),
    ServiceLifetime.Transient
    ));
//craete a blob account then uncomment it 
//builder.Services.Add(new ServiceDescriptor(
//    typeof(IAzureBlobService),
//    typeof(AzureBlobService),
//    ServiceLifetime.Transient
//    ));

//Add Controllers Services to the container
//builder.Services.AddControllers(); // for only controllers
builder.Services.AddControllersWithViews();

//Read the connection string from the appsettings.json file and store it in a variable.
string? _connectionString = builder.Configuration.GetConnectionString("EstoreAdminDb");

//Register the BrandRepository with the dependency injection container and configure it to use SQL Server with the connection string.
builder.Services.AddDbContext<BrandRepository>(options =>
{
    options.UseSqlServer(_connectionString);
});

// Register the BrandRepository DbContext and configure it to use SQL Server
builder.Services.AddDbContext<TypeRepository>(options =>
{
    options.UseSqlServer(_connectionString);
});

builder.Services.AddDbContext<ProductRepository>(options =>
{
    options.UseSqlServer(_connectionString);
});

builder.Services.AddDbContext<EstoreDBContext>(options =>
{
    options.UseSqlServer(_connectionString);
});

builder.Services.AddDbContext<ApplicationRepository>(options =>
{
    options.UseSqlServer(_connectionString);
});

builder.Services.AddIdentity<ApplicationModel, IdentityRole>(Options =>
{
    Options.Password.RequireDigit = true;
    Options.Password.RequiredLength = 8;

})
    .AddEntityFrameworkStores<ApplicationRepository>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

//User will be allowed for a particular action method or not
builder.Services.AddAuthorization();

var app = builder.Build();

//intialize the database and update db
using (var scope = app.Services.CreateScope())
{
    // Get the EstoreDBContext from the service provider
    var dbContext = scope.ServiceProvider.GetRequiredService<EstoreDBContext>();

    //Create a new database if it does not exist and apply any pending migrations to the database.
    dbContext.Database.EnsureCreated();

    //create a corresponding table
    //dbContext.Database.Migrate();

    SeedData.Initialize(dbContext);

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationModel>>(); // added

    var identityContext = scope.ServiceProvider.GetRequiredService<ApplicationRepository>(); // added
    identityContext.Database.Migrate(); // added

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); // added

    await DatabaseInitialiser.SeedDataAsync(userManager, roleManager);

    //if (!roleManager.RoleExistsAsync("User").GetAwaiter().GetResult()) // added
    //{
    //    roleManager.CreateAsync(new IdentityRole("User")).GetAwaiter().GetResult(); // added
    //}
}

//To Serve static Files such as css, javascript, and imagesfrom the wwwroot folder.
app.UseStaticFiles();

//Configure the HTTP request Pipeline with the routing
app.UseRouting();

//Configure the HTTP request Pipeline with the authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

//Map Controller endpoints
app.MapControllers();

//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;
//    var userManager = services.GetRequiredService<UserManager<ApplicationModel>>();
//    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
//    //await DatabaseInitialiser.SeedDataAsync(userManager, roleManager);

//}
//app.MapGet("/", () => "Hello World!");

app.Run();
