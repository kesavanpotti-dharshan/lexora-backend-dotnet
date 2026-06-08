namespace Lexora.Application.DTOs.Response;

public class TokenTransactionResponse
{
    public Guid Id { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public int Amount { get; set; }
    public int BalanceAfter { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
}