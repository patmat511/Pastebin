using System.ComponentModel.DataAnnotations;

namespace Pastebin.API.DTOs;

public record CreatePasteRequest
{
    [Required]
    [MinLength(1)]
    [MaxLength(1_000_000)]
    public string Content { get; init; } = string.Empty;

    [MaxLength(50)]
    public string Language { get; init; } = "plaintext";

    [RegularExpression("^(1h|1d|7d|never)$")]
    public string ExpiresIn { get; init; } = "never";
}