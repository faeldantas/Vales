namespace Vales.Application.DTOs.Voucher;

public class VoucherFilter
{
    public Guid? EmployeeId { get; set; }
    public bool? IsClosed { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
