namespace Vales.Application.DTOs.Voucher;

public class VoucherResponse
{
    public Guid Id { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeePosition { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public string? Notes { get; set; }
    public bool IsClosed { get; set; }
    public Guid? ClosingId { get; set; }
    public decimal TotalValue { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal NetTotal { get; set; }
    public IReadOnlyList<VoucherItemResponse> Items { get; set; } = new List<VoucherItemResponse>();
}
