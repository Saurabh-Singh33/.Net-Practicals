using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SmartCampusPortal.Data;
using SmartCampusPortal.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add Entity Framework Core with SQLite
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
                       ?? "Data Source=smartcampus.db";
builder.Services.AddDbContext<SmartCampusDbContext>(options =>
    options.UseSqlite(connectionString));

// 2. Register Application Business Services in Dependency Injection (DI)
builder.Services.AddScoped<ICampusCatalogService, CampusCatalogService>();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddScoped<IFacilityService, FacilityService>();

// 3. Add Controllers with Views & Configure JSON serialization to handle circular navigation properties
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// 4. Add OpenAPI documentation
builder.Services.AddOpenApi();

var app = builder.Build();

// 5. Initialize & Seed Database automatically on startup
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<SmartCampusDbContext>();
        DbInitializer.Initialize(context);
        app.Logger.LogInformation("Database initialized and verified successfully.");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "An error occurred while initializing the database.");
    }
}

// 6. Configure HTTP pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();
app.UseRouting();

// 7. Map OpenAPI and Interactive Scalar Documentation (/scalar/v1)
app.MapOpenApi();
app.MapScalarApiReference();

// 8. Map API & MVC Routes
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
