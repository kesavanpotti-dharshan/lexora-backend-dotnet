namespace Lexora.Application.DTOs.Response;

public class UserResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int TokenBalance { get; set; }
    public int TotalTokensUsed { get; set; }
    public DateTime CreatedAt { get; set; }
}