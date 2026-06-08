using Lexora.Application.Interfaces;
using Lexora.Domain.Entities;
using Lexora.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Infrastructure.Data.Repositories;

public class TokenTransactionRepository : Repository<TokenTransaction>, ITokenTransactionRepository
{
    public TokenTransactionRepository(LexoraDbContext context) : base(context) { }

    public async Task<IEnumerable<TokenTransaction>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet.Where(tt => tt.UserId == userId)
            .OrderByDescending(tt => tt.CreatedAt)
            .ToListAsync();
    }
}