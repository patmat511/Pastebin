using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Pastebin.API.Data;
using Pastebin.API.DTOs;
using Pastebin.API.Models;

namespace Pastebin.API.Services;

public class PasteService : IPasteService
{
    private const string CodeAlphabet = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private const int CodeLength = 8;
    private const int MaxCodeGenerationAttempts = 5;

    private readonly PastebinDbContext _db;
    private readonly ILogger<PasteService> _logger;

    public PasteService(PastebinDbContext db, ILogger<PasteService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<PasteResponse> CreateAsync(CreatePasteRequest request, CancellationToken cancellationToken = default)
    {
        var code = await GenerateUniqueCodeAsync(cancellationToken);

        var paste = new Paste
        {
            Id = Guid.NewGuid(),
            Code = code,
            Content = request.Content,
            Language = request.Language,
            ExpiresAt = CalculateExpiresAt(request.ExpiresIn),
            CreatedAt = DateTime.UtcNow
        };

        _db.Pastes.Add(paste);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Created paste {Code} (language={Language}, expiresAt={ExpiresAt})",
            paste.Code, paste.Language, paste.ExpiresAt);

        return MapToResponse(paste);
    }

    public async Task<PasteResponse?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var paste = await _db.Pastes
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Code == code, cancellationToken);

        if (paste is null)
        {
            return null;
        }

        if (paste.ExpiresAt.HasValue && paste.ExpiresAt.Value < DateTime.UtcNow)
        {
            _logger.LogInformation("Paste {Code} requested but already expired at {ExpiresAt}",
                code, paste.ExpiresAt);
            return null;
        }

        var rowsAffected = await _db.Pastes
            .Where(p => p.Code == code)
            .ExecuteUpdateAsync(
                setters => setters.SetProperty(p => p.ViewCount, p => p.ViewCount + 1),
                cancellationToken);

        if (rowsAffected == 0)
        {
            _logger.LogWarning("Paste {Code} disappeared between SELECT and UPDATE", code);
            return null;
        }

        paste.ViewCount += 1;
        return MapToResponse(paste);
    }

    public async Task<bool> DeleteByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var rowsAffected = await _db.Pastes
            .Where(p => p.Code == code)
            .ExecuteDeleteAsync(cancellationToken);

        if (rowsAffected > 0)
        {
            _logger.LogInformation("Deleted paste {Code}", code);
            return true;
        }

        return false;
    }
    private async Task<string> GenerateUniqueCodeAsync(CancellationToken cancellationToken)
    {
        for (var attempt = 0; attempt < MaxCodeGenerationAttempts; attempt++)
        {
            var candidate = GenerateRandomCode();

            var exists = await _db.Pastes
                .AsNoTracking()
                .AnyAsync(p => p.Code == candidate, cancellationToken);

            if (!exists)
            {
                return candidate;
            }

            _logger.LogWarning("Code collision on attempt {Attempt}: {Code}", attempt + 1, candidate);
        }

        throw new InvalidOperationException(
            $"Failed to generate unique paste code after {MaxCodeGenerationAttempts} attempts.");
    }

    private static string GenerateRandomCode()
    {
        var buffer = new char[CodeLength];
        for (var i = 0; i < CodeLength; i++)
        {
            var index = RandomNumberGenerator.GetInt32(CodeAlphabet.Length);
            buffer[i] = CodeAlphabet[index];
        }
        return new string(buffer);
    }

    private static DateTime? CalculateExpiresAt(string expiresIn) => expiresIn switch
    {
        "1h" => DateTime.UtcNow.AddHours(1),
        "1d" => DateTime.UtcNow.AddDays(1),
        "7d" => DateTime.UtcNow.AddDays(7),
        "never" => null,
        _ => null
    };

    private static PasteResponse MapToResponse(Paste paste) => new()
    {
        Code = paste.Code,
        Content = paste.Content,
        Language = paste.Language,
        ViewCount = paste.ViewCount,
        ExpiresAt = paste.ExpiresAt,
        CreatedAt = paste.CreatedAt
    };
}