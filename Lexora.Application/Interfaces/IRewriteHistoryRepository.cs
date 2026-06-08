using Lexora.Domain.Entities;

namespace Lexora.Application.Interfaces;

public interface IRewriteHistoryRepository : IRepository<RewriteHistory>
{
    Task<IEnumerable<RewriteHistory>> GetByUserIdAsync(Guid userId);
}