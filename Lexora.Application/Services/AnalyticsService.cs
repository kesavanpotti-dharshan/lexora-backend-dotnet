using Lexora.Application.DTOs.Response;
using Lexora.Application.Interfaces;

namespace Lexora.Application.Services;

public class AnalyticsService : IAnalyticsService
{
    private readonly IUserRepository _userRepository;
    private readonly IRewriteHistoryRepository _rewriteHistoryRepository;

    public AnalyticsService(IUserRepository userRepository, IRewriteHistoryRepository rewriteHistoryRepository)
    {
        _userRepository = userRepository;
        _rewriteHistoryRepository = rewriteHistoryRepository;
    }

    public async Task<UsageStatsResponse> GetUsageStatsAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("User not found");

        var rewriteHistory = await _rewriteHistoryRepository.GetByUserIdAsync(userId);
        var rewrites = rewriteHistory.ToList();

        var stats = new UsageStatsResponse
        {
            TotalRewrites = rewrites.Count,
            TotalTokensConsumed = rewrites.Sum(r => r.TotalTokensUsed),
            TokensRemainingBalance = user.TokenBalance,
            AverageTokensPerRewrite = rewrites.Count > 0 ? (double)rewrites.Sum(r => r.TotalTokensUsed) / rewrites.Count : 0,
            LastRewriteAt = rewrites.FirstOrDefault()?.CreatedAt,
            RewritesByTone = rewrites.GroupBy(r => r.Tone).ToDictionary(g => g.Key, g => g.Count()),
            RewritesByPurpose = rewrites.GroupBy(r => r.Purpose).ToDictionary(g => g.Key, g => g.Count())
        };

        return stats;
    }
}