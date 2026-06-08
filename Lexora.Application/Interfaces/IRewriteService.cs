using Lexora.Application.DTOs.Request;
using Lexora.Application.DTOs.Response;

namespace Lexora.Application.Interfaces;

public interface IRewriteService
{
    Task<RewriteResponse> RewriteAsync(Guid userId, RewriteRequest request);
    Task<IEnumerable<RewriteResponse>> GetHistoryAsync(Guid userId);
}