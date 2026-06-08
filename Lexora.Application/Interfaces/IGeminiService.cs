namespace Lexora.Application.Interfaces;

public interface IGeminiService
{
    Task<(string rewrittenText, int inputTokens, int outputTokens)> RewriteTextAsync(
        string text, string tone, string style, string purpose, string recipient, string length);
}