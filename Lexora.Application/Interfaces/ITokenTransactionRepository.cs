using Lexora.Domain.Entities;

namespace Lexora.Application.Interfaces;

public interface ITokenTransactionRepository : IRepository<TokenTransaction>
{
    Task<IEnumerable<TokenTransaction>> GetByUserIdAsync(Guid userId);
}