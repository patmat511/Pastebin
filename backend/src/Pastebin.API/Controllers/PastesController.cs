using Microsoft.AspNetCore.Mvc;
using Pastebin.API.DTOs;
using Pastebin.API.Services;

namespace Pastebin.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PastesController : ControllerBase
{
    private readonly IPasteService _pasteService;

    public PastesController(IPasteService pasteService)
    {
        _pasteService = pasteService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(PasteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PasteResponse>> Create(
        [FromBody] CreatePasteRequest request,
        CancellationToken cancellationToken)
    {
        var paste = await _pasteService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(
            nameof(GetByCode),
            new { code = paste.Code },
            paste);
    }

    [HttpGet("{code}")]
    [ProducesResponseType(typeof(PasteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PasteResponse>> GetByCode(
        string code,
        CancellationToken cancellationToken)
    {
        var paste = await _pasteService.GetByCodeAsync(code, cancellationToken);

        if (paste is null)
        {
            return NotFound();
        }

        return Ok(paste);
    }

    [HttpDelete("{code}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        string code,
        CancellationToken cancellationToken)
    {
        var deleted = await _pasteService.DeleteByCodeAsync(code, cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}