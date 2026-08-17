namespace Vales.Application.DTOs.Closing;

public class ClosingItemResponse
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeePosition { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int VouchersCount { get; set; }
}
