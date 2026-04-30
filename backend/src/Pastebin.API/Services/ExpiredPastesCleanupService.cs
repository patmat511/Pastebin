using Microsoft.EntityFrameworkCore;
using Pastebin.API.Data;

namespace Pastebin.API.Services;

public class ExpiredPastesCleanupService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExpiredPastesCleanupService> _logger;

    public ExpiredPastesCleanupService(
        IServiceScopeFactory scopeFactory,
        ILogger<ExpiredPastesCleanupService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Expired pastes cleanup service started (interval: {Interval})", Interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupExpiredPastesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during expired pastes cleanup");
            }

            try
            {
                await Task.Delay(Interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("Expired pastes cleanup service stopped");
    }

    private async Task CleanupExpiredPastesAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PastebinDbContext>();

        var rowsAffected = await db.Pastes
            .Where(p => p.ExpiresAt != null && p.ExpiresAt < DateTime.UtcNow)
            .ExecuteDeleteAsync(cancellationToken);

        if (rowsAffected > 0)
        {
            _logger.LogInformation("Cleaned up {Count} expired pastes", rowsAffected);
        }
    }
}