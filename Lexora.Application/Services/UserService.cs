using Lexora.Application.DTOs.Response;
using Lexora.Application.Interfaces;

namespace Lexora.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenTransactionRepository _tokenTransactionRepository;

    public UserService(IUserRepository userRepository, ITokenTransactionRepository tokenTransactionRepository)
    {
        _userRepository = userRepository;
        _tokenTransactionRepository = tokenTransactionRepository;
    }

    public async Task<UserResponse> GetProfileAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("User not found");

        return new UserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            TokenBalance = user.TokenBalance,
            TotalTokensUsed = user.TotalTokensUsed,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<TokenBalanceResponse> GetTokenBalanceAsync(Guid userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("User not found");

        return new TokenBalanceResponse
        {
            Balance = user.TokenBalance,
            TotalTokensUsed = user.TotalTokensUsed
        };
    }

    public async Task<IEnumerable<TokenTransactionResponse>> GetTokenTransactionsAsync(Guid userId)
    {
        var transactions = await _tokenTransactionRepository.GetByUserIdAsync(userId);
        return transactions.Select(t => new TokenTransactionResponse
        {
            Id = t.Id,
            TransactionType = t.TransactionType,
            Amount = t.Amount,
            BalanceAfter = t.BalanceAfter,
            Description = t.Description,
            CreatedAt = t.CreatedAt
        });
    }
}