using Lexora.Application.Interfaces;
using Lexora.Domain.Entities;
using Lexora.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Infrastructure.Data.Repositories;

public class RewriteHistoryRepository : Repository<RewriteHistory>, IRewriteHistoryRepository
{
    public RewriteHistoryRepository(LexoraDbContext context) : base(context) { }

    public async Task<IEnumerable<RewriteHistory>> GetByUserIdAsync(Guid userId)
    {
        return await _dbSet.Where(rh => rh.UserId == userId)
            .OrderByDescending(rh => rh.CreatedAt)
            .ToListAsync();
    }
}