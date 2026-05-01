using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Pastebin.API.Data;
using Pastebin.API.DTOs;
using Pastebin.API.Services;
using Microsoft.Data.Sqlite;

namespace Pastebin.API.Tests.Services;

public class PasteServiceTests
{
    private static PastebinDbContext CreateInMemoryContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<PastebinDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new PastebinDbContext(options);
        context.Database.EnsureCreated();

        return context;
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

    [Fact]
    public async Task GetByCodeAsync_WhenPasteExists_ShouldReturnPaste()
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        var created = await sut.CreateAsync(new CreatePasteRequest
        {
            Content = "hello world",
            Language = "csharp",
            ExpiresIn = "never"
        });

        var result = await sut.GetByCodeAsync(created.Code);

        Assert.NotNull(result);
        Assert.Equal(created.Code, result.Code);
        Assert.Equal("hello world", result.Content);
        Assert.Equal("csharp", result.Language);
    }

    [Fact]
    public async Task GetByCodeAsync_WhenPasteDoesNotExist_ShouldReturnNull()
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        var result = await sut.GetByCodeAsync("nonexist");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByCodeAsync_WhenPasteIsExpired_ShouldReturnNull()
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        db.Pastes.Add(new Pastebin.API.Models.Paste
        {
            Code = "expired1",
            Content = "old content",
            Language = "plaintext",
            ExpiresAt = DateTime.UtcNow.AddHours(-1),
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        });
        await db.SaveChangesAsync();

        var result = await sut.GetByCodeAsync("expired1");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByCodeAsync_ShouldIncrementViewCount()
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        var created = await sut.CreateAsync(new CreatePasteRequest
        {
            Content = "test",
            ExpiresIn = "never"
        });

        await sut.GetByCodeAsync(created.Code);
        await sut.GetByCodeAsync(created.Code);
        var third = await sut.GetByCodeAsync(created.Code);

        Assert.NotNull(third);
        Assert.Equal(3, third.ViewCount);
    }

    [Fact]
    public async Task DeleteByCodeAsync_WhenPasteExists_ShouldReturnTrueAndRemovePaste()
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        var created = await sut.CreateAsync(new CreatePasteRequest
        {
            Content = "to be deleted",
            ExpiresIn = "never"
        });

        var deleteResult = await sut.DeleteByCodeAsync(created.Code);
        var afterDelete = await sut.GetByCodeAsync(created.Code);

        Assert.True(deleteResult);
        Assert.Null(afterDelete);
    }

    [Fact]
    public async Task DeleteByCodeAsync_WhenPasteDoesNotExist_ShouldReturnFalse()
    {
        await using var db = CreateInMemoryContext();
        var sut = CreateSut(db);

        var result = await sut.DeleteByCodeAsync("nonexist");

        Assert.False(result);
    }
}