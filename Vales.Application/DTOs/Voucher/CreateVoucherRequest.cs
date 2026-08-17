namespace Vales.Application.DTOs.Voucher;

public class CreateVoucherRequest
{
    public Guid EmployeeId { get; set; }
    public string? Notes { get; set; }
    public List<VoucherItemRequest> Items { get; set; } = new();
}
