using Lexora.Application.DTOs.Response;

namespace Lexora.Application.Interfaces;

public interface IUserService
{
    Task<UserResponse> GetProfileAsync(Guid userId);
    Task<TokenBalanceResponse> GetTokenBalanceAsync(Guid userId);
    Task<IEnumerable<TokenTransactionResponse>> GetTokenTransactionsAsync(Guid userId);
}