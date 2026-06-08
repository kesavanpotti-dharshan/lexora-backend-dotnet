using Lexora.Application.Interfaces;
using Lexora.Domain.Entities;
using Lexora.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Lexora.Infrastructure.Data.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(LexoraDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }
}