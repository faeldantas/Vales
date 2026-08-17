namespace Vales.Application.DTOs.Closing;

public class ClosingResponse
{
    public Guid Id { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }
    public DateTime ClosingDate { get; set; }
    public Guid ClosedByUserId { get; set; }
    public string ClosedByUserName { get; set; } = string.Empty;
    public decimal TotalAmountDeducted { get; set; }
    public int TotalEmployeesCount { get; set; }
    public string? Notes { get; set; }
    public IReadOnlyList<ClosingItemResponse> Items { get; set; } = new List<ClosingItemResponse>();
}
