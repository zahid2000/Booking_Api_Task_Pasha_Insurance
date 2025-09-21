using Booking.API.Data;
using Booking.API.Middlewares;
using Booking.API.Services;
using Booking.API.Services.Interfaces;
using Booking.API.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register services
builder.Services.AddScoped<IHomeService, HomeService>();

builder.Services.AddSingleton<LoggingMiddlewares>();
// Add FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<GetAvailableHomesRequestValidator>();

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck("memory", () =>
    {
        var memoryUsage = GC.GetTotalMemory(false);
        var maxMemory = 500 * 1024 * 1024; // 500MB threshold
        return memoryUsage < maxMemory
            ? Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy($"Memory usage: {memoryUsage / 1024 / 1024}MB")
            : Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy($"High memory usage: {memoryUsage / 1024 / 1024}MB");
    })
    .AddCheck("homes_data", () =>
    {
        var homeCount = InMemoryHomeData.Homes.Count;
        return homeCount > 0
            ? Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy($"Homes loaded: {homeCount}")
            : Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Unhealthy("No homes data available");
    });

// Add logging
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
    logging.AddEventSourceLogger();
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<LoggingMiddlewares>();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Map health check endpoint
app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var response = new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description,
                duration = entry.Value.Duration.TotalMilliseconds
            }),
            totalDuration = report.TotalDuration.TotalMilliseconds
        };
        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(response));
    }
});

// Add a simple metrics endpoint
app.MapGet("/metrics", () =>
{
    var homeCount = InMemoryHomeData.Homes.Count;
    var cacheSize = HomeService.GetCacheSize();
    var memoryUsage = GC.GetTotalMemory(false);

    return new
    {
        homes = new { total = homeCount },
        cache = new { size = cacheSize },
        memory = new { usageMB = memoryUsage / 1024 / 1024 },
        timestamp = DateTime.UtcNow
    };
});

app.Run();

public partial class Program { }