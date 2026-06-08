namespace Lexora.Application.DTOs.Response;

public class RewriteResponse
{
    public Guid Id { get; set; }
    public string RewrittenText { get; set; } = string.Empty;
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public int TotalTokensUsed { get; set; }
    public int TokenBalanceAfter { get; set; }
}