using Scalar.AspNetCore;
using StudentManagementApi.Middleware;
using StudentManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. Configure Services (Dependency Injection)
// ==========================================

// Add controllers support with automatic model validation
builder.Services.AddControllers();

// Register the StudentService as a singleton in-memory repository
builder.Services.AddSingleton<IStudentService, StudentService>();

// Register OpenAPI spec generation
builder.Services.AddOpenApi();

var app = builder.Build();

// ==========================================
// 2. Configure HTTP Request Pipeline (Middleware)
// ==========================================

// Middleware 1: Global Exception Handler (outermost to catch errors from all inner middleware & endpoints)
app.UseGlobalExceptionHandler();

// Middleware 2: Correlation ID generator and header propagator
app.UseCorrelationId();

// Middleware 3: Custom Request Logging and Performance Timing
app.UseRequestLogging();

// Interactive API Documentation via OpenAPI & Scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Route requests to Controller actions
app.MapControllers();

app.Run();
