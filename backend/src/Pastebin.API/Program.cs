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
builder.Services.AddHostedService<ExpiredPastesCleanupService>();
builder.Services.AddHealthChecks().AddDbContextCheck<PastebinDbContext>("database");

// CORS - allow Angular dev server during local development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDevServer", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();


// Initialization
if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PastebinDbContext>();
    await db.Database.MigrateAsync();
}


// HTTP pipeline configuration
if (app.Environment.IsDevelopment())
{
    app.UseCors("AngularDevServer");
    app.MapOpenApi();
    app.MapScalarApiReference(opt =>
    {
        opt.WithTheme(ScalarTheme.DeepSpace);
    });
}

app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = _ => false
});

app.MapHealthChecks("/health/ready");

app.MapControllers();

app.Run();