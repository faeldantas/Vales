namespace Vales.Application.DTOs.Voucher;

public class VoucherSummaryResponse
{
    public int TotalVouchers { get; set; }
    public decimal TotalGrossAmount { get; set; }
    public decimal TotalDiscounts { get; set; }
    public decimal TotalNetAmount { get; set; }
    public int OpenVouchersCount { get; set; }
    public decimal OpenVouchersAmount { get; set; }
}
