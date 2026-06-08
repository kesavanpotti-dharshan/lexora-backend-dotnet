namespace Lexora.Application.DTOs.Request;

public class RewriteRequest
{
    public string Text { get; set; } = string.Empty;
    public string Tone { get; set; } = string.Empty;
    public string Style { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string Recipient { get; set; } = string.Empty;
    public string Length { get; set; } = string.Empty;
}