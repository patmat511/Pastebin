namespace Pastebin.API.DTOs;

public record PasteResponse
{
    public string Code { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public string Language { get; init; } = "plaintext";
    public int ViewCount { get; init; }
    public DateTime? ExpiresAt { get; init; }
    public DateTime CreatedAt { get; init; }
}