using Lexora.Application.DTOs.Request;
using Lexora.Application.DTOs.Response;
using Lexora.Application.Interfaces;
using Lexora.Domain.Entities;

namespace Lexora.Application.Services;

public class RewriteService : IRewriteService
{
    private readonly IGeminiService _geminiService;
    private readonly IUserRepository _userRepository;
    private readonly IRewriteHistoryRepository _rewriteHistoryRepository;
    private readonly ITokenTransactionRepository _tokenTransactionRepository;

    public RewriteService(
        IGeminiService geminiService,
        IUserRepository userRepository,
        IRewriteHistoryRepository rewriteHistoryRepository,
        ITokenTransactionRepository tokenTransactionRepository)
    {
        _geminiService = geminiService;
        _userRepository = userRepository;
        _rewriteHistoryRepository = rewriteHistoryRepository;
        _tokenTransactionRepository = tokenTransactionRepository;
    }

    public async Task<RewriteResponse> RewriteAsync(Guid userId, RewriteRequest request)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("User not found");

        // Call Gemini API
        var (rewrittenText, inputTokens, outputTokens) = await _geminiService.RewriteTextAsync(
            request.Text, request.Tone, request.Style, request.Purpose, request.Recipient, request.Length);

        var totalTokensUsed = inputTokens + outputTokens;

        // Check token balance
        if (user.TokenBalance < totalTokensUsed)
            throw new Exception("Insufficient token balance");

        // Deduct tokens
        user.TokenBalance -= totalTokensUsed;
        user.TotalTokensUsed += totalTokensUsed;
        await _userRepository.UpdateAsync(user);

        // Log to history (metadata only - no email body stored)
        var history = new RewriteHistory
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Tone = request.Tone,
            Style = request.Style,
            Purpose = request.Purpose,
            Recipient = request.Recipient,
            Length = request.Length,
            InputTokens = inputTokens,
            OutputTokens = outputTokens,
            TotalTokensUsed = totalTokensUsed,
            CreatedAt = DateTime.UtcNow
        };
        await _rewriteHistoryRepository.AddAsync(history);

        // Log token transaction
        var transaction = new TokenTransaction
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TransactionType = "rewrite",
            Amount = -totalTokensUsed,
            BalanceAfter = user.TokenBalance,
            ReferenceId = history.Id,
            Description = $"Rewrite: {request.Tone} tone, {request.Style} style",
            CreatedAt = DateTime.UtcNow
        };
        await _tokenTransactionRepository.AddAsync(transaction);

        await _userRepository.SaveChangesAsync();

        return new RewriteResponse
        {
            Id = history.Id,
            RewrittenText = rewrittenText,
            InputTokens = inputTokens,
            OutputTokens = outputTokens,
            TotalTokensUsed = totalTokensUsed,
            TokenBalanceAfter = user.TokenBalance
        };
    }

    public async Task<IEnumerable<RewriteResponse>> GetHistoryAsync(Guid userId)
    {
        var histories = await _rewriteHistoryRepository.GetByUserIdAsync(userId);
        return histories.Select(h => new RewriteResponse
        {
            Id = h.Id,
            RewrittenText = "***", // Security: Don't return text from history
            InputTokens = h.InputTokens,
            OutputTokens = h.OutputTokens,
            TotalTokensUsed = h.TotalTokensUsed,
            TokenBalanceAfter = 0 // Placeholder
        });
    }
}