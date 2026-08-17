namespace Vales.Application.DTOs.Closing;

public record ExecuteClosingRequest(
    int Year,
    int Month,
    string? Notes = null
);
