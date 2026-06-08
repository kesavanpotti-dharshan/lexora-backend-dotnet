using Lexora.Application.DTOs.Response;

namespace Lexora.Application.Interfaces;

public interface IAnalyticsService
{
    Task<UsageStatsResponse> GetUsageStatsAsync(Guid userId);
}