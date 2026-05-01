using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Pastebin.API.Data;
using Pastebin.API.DTOs;
using Pastebin.API.Services;

namespace Pastebin.API.Tests.Services;

public class PasteServiceTests
{
    private static PastebinDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<PastebinDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new PastebinDbContext(options);
    }

    private static PasteService CreateSut(PastebinDbContext db)
        => new(db, NullLogger<PasteService>.Instance);

    [Fact]
    public async Task CreateAsync_ShouldGenerateEightCharacterCode()
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        var request = new CreatePasteRequest
        {
            Content = "test content",
            Language = "csharp",
            ExpiresIn = "never"
        };

        var result = await sut.CreateAsync(request);

        Assert.NotNull(result.Code);
        Assert.Equal(8, result.Code.Length);
    }

    [Fact]
    public async Task CreateAsync_WithExpiresIn1h_ShouldSetExpiresAtOneHourLater()
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        var before = DateTime.UtcNow;
        var request = new CreatePasteRequest
        {
            Content = "test",
            ExpiresIn = "1h"
        };

        var result = await sut.CreateAsync(request);

        var after = DateTime.UtcNow;
        Assert.NotNull(result.ExpiresAt);
        Assert.InRange(
            result.ExpiresAt.Value,
            before.AddHours(1),
            after.AddHours(1));
    }

    [Fact]
    public async Task CreateAsync_WithExpiresInNever_ShouldHaveNullExpiresAt()
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        var request = new CreatePasteRequest
        {
            Content = "test",
            ExpiresIn = "never"
        };

        var result = await sut.CreateAsync(request);

        Assert.Null(result.ExpiresAt);
    }

    [Theory]
    [InlineData("1h", 1, 0)]
    [InlineData("1d", 24, 0)]
    [InlineData("7d", 168, 0)]
    public async Task CreateAsync_WithDifferentExpiresIn_ShouldSetCorrectExpiresAt(
        string expiresIn,
        int expectedHoursFromNow,
        int toleranceSeconds)
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        var before = DateTime.UtcNow;
        var request = new CreatePasteRequest
        {
            Content = "test",
            ExpiresIn = expiresIn
        };

        var result = await sut.CreateAsync(request);

        Assert.NotNull(result.ExpiresAt);
        var expected = before.AddHours(expectedHoursFromNow);
        var diff = Math.Abs((result.ExpiresAt.Value - expected).TotalSeconds);
        Assert.True(diff < 5, $"Expected {expected}, got {result.ExpiresAt.Value}, diff={diff}s");
    }
}