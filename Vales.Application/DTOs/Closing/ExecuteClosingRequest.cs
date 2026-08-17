namespace Vales.Application.DTOs.Closing;

public class ExecuteClosingRequest
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string? Notes { get; set; }
}
