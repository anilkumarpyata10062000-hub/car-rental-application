using CarRental.Api.Providers;
using CarRental.Api.Services;
using Microsoft.OpenApi.Models;

// Sanitize ASPNETCORE_URLS early so Kestrel reads a valid URL/scheme
var urlsFromEnv = System.Environment.GetEnvironmentVariable("ASPNETCORE_URLS");
if (!string.IsNullOrEmpty(urlsFromEnv) && urlsFromEnv.Contains("]("))
{
    var start = urlsFromEnv.IndexOf("](");
    var end = urlsFromEnv.IndexOf(")", start);
    if (start >= 0 && end > start)
    {
        var extracted = urlsFromEnv.Substring(start + 2, end - (start + 2));
        System.Environment.SetEnvironmentVariable("ASPNETCORE_URLS", extracted);
    }
}

var builder = WebApplication.CreateBuilder(args);

// Register controllers (attribute routing) so MVC controllers like CarRentalController are mapped
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CarRental API", Version = "v1" });
});

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Register providers — add new providers here only
builder.Services.AddSingleton<ICarRentalProvider, PremiumDriveProvider>();
builder.Services.AddSingleton<ICarRentalProvider, BudgetWheelsProvider>();
builder.Services.AddSingleton<ICarRentalProvider, RoadRunnerProvider>();

// Core services
builder.Services.AddSingleton<CarSearchService>();
builder.Services.AddSingleton<BookingService>();
builder.Services.AddSingleton<DocumentValidationService>();
// Location registry used by controllers
builder.Services.AddSingleton<LocationRegistry>();

var app = builder.Build();

// Enable routing middleware
app.UseRouting();

// Enable Swagger UI for easier debugging (available in all environments)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CarRental API v1");
    c.RoutePrefix = string.Empty; // serve swagger at app root
});

app.UseCors();

// Authorization (no auth configured but keep pipeline standard)
app.UseAuthorization();

// Register endpoints (use attribute routed controllers)
app.MapControllers();

app.Run();

// Make Program accessible to integration tests
public partial class Program { }
