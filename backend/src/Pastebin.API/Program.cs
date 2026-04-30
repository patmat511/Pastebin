using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Pastebin.API.Data;
using Pastebin.API.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Logging - JSON for production/containers, simple console for local development
if (builder.Environment.IsDevelopment())
{
    builder.Logging.AddSimpleConsole(options =>
    {
        options.SingleLine = true;
        options.TimestampFormat = "HH:mm:ss ";
    });
}
else
{
    builder.Logging.AddJsonConsole(options =>
    {
        options.IncludeScopes = true;
        options.UseUtcTimestamp = true;
        options.JsonWriterOptions = new System.Text.Json.JsonWriterOptions
        {
            Indented = false
        };
    });
}

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Postgresql Database connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<PastebinDbContext>(options =>
    options.UseNpgsql(connectionString));


// Register services and health checks
builder.Services.AddScoped<IPasteService, PasteService>();
builder.Services.AddHealthChecks().AddDbContextCheck<PastebinDbContext>("database");



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready");

app.MapControllers();

app.Run();