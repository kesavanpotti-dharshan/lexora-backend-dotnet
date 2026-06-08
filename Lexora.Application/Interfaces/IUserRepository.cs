using Lexora.Domain.Entities;

namespace Lexora.Application.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}