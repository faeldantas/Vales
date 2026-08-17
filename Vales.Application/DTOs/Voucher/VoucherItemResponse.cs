namespace Vales.Application.DTOs.Voucher;

public class VoucherItemResponse
{
    public Guid Id { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public decimal Discount { get; set; }
    public decimal NetValue { get; set; }
}
