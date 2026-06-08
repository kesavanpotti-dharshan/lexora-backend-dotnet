namespace Lexora.Application.DTOs.Response;

public class UsageStatsResponse
{
    public int TotalRewrites { get; set; }
    public int TotalTokensConsumed { get; set; }
    public int TokensRemainingBalance { get; set; }
    public double AverageTokensPerRewrite { get; set; }
    public DateTime? LastRewriteAt { get; set; }
    public Dictionary<string, int> RewritesByTone { get; set; } = new();
    public Dictionary<string, int> RewritesByPurpose { get; set; } = new();
}