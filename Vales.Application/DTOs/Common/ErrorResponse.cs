namespace Vales.Application.DTOs.Common;

public class ErrorResponse
{
    public int Status { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string? Instance { get; set; }
    public IDictionary<string, string[]>? Errors { get; set; }
}
