using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.EntityFrameworkCore;
using Pastebin.API.Data;
using Pastebin.API.Services;

var builder = WebApplication.CreateBuilder(args);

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
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready");

app.MapControllers();

app.Run();