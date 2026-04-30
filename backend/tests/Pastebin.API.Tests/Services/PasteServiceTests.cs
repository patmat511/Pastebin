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
}