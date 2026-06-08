namespace Lexora.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool EmailVerified { get; set; }
    public int TokenBalance { get; set; } = 5000;
    public int TotalTokensUsed { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
    public ICollection<EmailVerificationToken> VerificationTokens { get; set; } = [];
    public ICollection<RewriteHistory> RewriteHistory { get; set; } = [];
    public ICollection<TokenTransaction> TokenTransactions { get; set; } = [];
}