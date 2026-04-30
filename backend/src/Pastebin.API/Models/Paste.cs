namespace Pastebin.API.Models;

public class Paste
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public string Language { get; set; } = "plaintext";

    public int ViewCount { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; }
}