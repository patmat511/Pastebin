using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Pastebin.API.Controllers;
using Pastebin.API.DTOs;
using Pastebin.API.Services;

namespace Pastebin.API.Tests.Controllers;

public class PastesControllerTests
{
    private readonly Mock<IPasteService> _serviceMock = new();

    private PastesController CreateSut() => new(_serviceMock.Object);

    [Fact]
    public async Task Create_ShouldReturn201CreatedWithLocation()
    {
        var request = new CreatePasteRequest
        {
            Content = "hello",
            Language = "csharp",
            ExpiresIn = "1h"
        };

        var serviceResponse = new PasteResponse
        {
            Code = "eeeee1",
            Content = "hello",
            Language = "csharp",
            CreatedAt = DateTime.UtcNow
        };

        _serviceMock
            .Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResponse);

        var sut = CreateSut();

        var result = await sut.Create(request, CancellationToken.None);

        var createdAt = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(StatusCodes.Status201Created, createdAt.StatusCode);
        Assert.Equal(nameof(PastesController.GetByCode), createdAt.ActionName);
        Assert.Equal("eeeee1", createdAt.RouteValues?["code"]);
        Assert.Same(serviceResponse, createdAt.Value);
    }

    [Fact]
    public async Task GetByCode_WhenPasteExists_ShouldReturn200WithPaste()
    {
        var serviceResponse = new PasteResponse { Code = "eeeee1", Content = "hello" };

        _serviceMock
            .Setup(s => s.GetByCodeAsync("eeeee1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(serviceResponse);

        var sut = CreateSut();

        var result = await sut.GetByCode("eeeee1", CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        Assert.Same(serviceResponse, ok.Value);
    }

    [Fact]
    public async Task GetByCode_WhenPasteDoesNotExist_ShouldReturn404()
    {
        _serviceMock
            .Setup(s => s.GetByCodeAsync("missing", It.IsAny<CancellationToken>()))
            .ReturnsAsync((PasteResponse?)null);

        var sut = CreateSut();

        var result = await sut.GetByCode("missing", CancellationToken.None);

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Delete_WhenPasteExists_ShouldReturn204NoContent()
    {
        _serviceMock
            .Setup(s => s.DeleteByCodeAsync("eeeee1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var sut = CreateSut();

        var result = await sut.Delete("eeeee1", CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_WhenPasteDoesNotExist_ShouldReturn404()
    {
        _serviceMock
            .Setup(s => s.DeleteByCodeAsync("missing", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var sut = CreateSut();

        var result = await sut.Delete("missing", CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}