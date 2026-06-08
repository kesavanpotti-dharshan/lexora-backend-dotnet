using Lexora.Application.DTOs.Request;
using Lexora.Application.DTOs.Response;

namespace Lexora.Application.Interfaces;

public interface IAuthService
{
    Task<UserResponse> RegisterAsync(RegisterRequest request);
    Task<TokenResponse> LoginAsync(LoginRequest request);
    Task<TokenResponse> RefreshTokenAsync(string refreshToken);
    Task VerifyEmailAsync(string token);
}