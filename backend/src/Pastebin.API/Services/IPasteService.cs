using Pastebin.API.DTOs;

namespace Pastebin.API.Services;

public interface IPasteService
{
    Task<PasteResponse> CreateAsync(CreatePasteRequest request, CancellationToken cancellationToken = default);

    Task<PasteResponse?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<bool> DeleteByCodeAsync(string code, CancellationToken cancellationToken = default);
}