namespace Vales.Application.DTOs.Closing;

public class ClosingEmployeePreviewResponse
{
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeePosition { get; set; } = string.Empty;
    public decimal TotalAmountToDeduct { get; set; }
    public int VouchersCount { get; set; }
}
