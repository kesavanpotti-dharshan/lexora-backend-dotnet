namespace Lexora.Domain.Entities;

public class RewriteHistory
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Tone { get; set; } = string.Empty;
    public string Style { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string Recipient { get; set; } = string.Empty;
    public string Length { get; set; } = string.Empty;
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public int TotalTokensUsed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}