using System.Text;
using System.Text.Json;
using Lexora.Application.Interfaces;
using Microsoft.Extensions.Configuration;

namespace Lexora.Infrastructure.Services.ExternalServices.GeminiAPI;

public class GeminiService : IGeminiService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

    public GeminiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Gemini:ApiKey"] ?? throw new Exception("Gemini API key not configured");
    }

    public async Task<(string rewrittenText, int inputTokens, int outputTokens)> RewriteTextAsync(
        string text, string tone, string style, string purpose, string recipient, string length)
    {
        var systemPrompt = BuildSystemPrompt(tone, style, purpose, recipient, length);
        var requestBody = new
        {
            systemInstruction = new { parts = new[] { new { text = systemPrompt } } },
            contents = new[]
            {
                new
                {
                    parts = new[] { new { text = text } }
                }
            },
            generationConfig = new
            {
                temperature = 0.7,
                topP = 0.9,
                topK = 40,
                maxOutputTokens = 2048
            }
        };

        var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync($"{BaseUrl}?key={_apiKey}", jsonContent);

        if (!response.IsSuccessStatusCode)
            throw new Exception("Gemini API call failed");

        var responseContent = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(responseContent);
        var root = jsonDoc.RootElement;

        var rewrittenText = root
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "";

        var inputTokens = root.GetProperty("usageMetadata").GetProperty("promptTokenCount").GetInt32();
        var outputTokens = root.GetProperty("usageMetadata").GetProperty("candidatesTokenCount").GetInt32();

        return (rewrittenText, inputTokens, outputTokens);
    }

    private string BuildSystemPrompt(string tone, string style, string purpose, string recipient, string length)
    {
        return $@"You are a professional email and message rewriting assistant.

Rewrite the provided text with the following parameters:
- Tone: {tone} (Professional, Casual, Friendly, Assertive, Empathetic)
- Style: {style} (Concise, Detailed, Formal, Conversational)
- Purpose: {purpose} (FollowUp, Introduction, Apology, Request, Rejection)
- Recipient: {recipient} (Manager, Client, Colleague, Recruiter)
- Length: {length} (Short, Medium, Long)

Provide ONLY the rewritten text, no explanations or metadata.";
    }
}