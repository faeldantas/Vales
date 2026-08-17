using Vales.Application.DTOs.Voucher;

namespace Vales.Application.DTOs.Dashboard;

public class DashboardMetricsResponse
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int InactiveEmployees { get; set; }
    public decimal CurrentPeriodTotalConsumed { get; set; }
    public int CurrentPeriodTotalVouchers { get; set; }
    public decimal ProjectedPayrollDeduction { get; set; }
    public decimal AverageVoucherValue { get; set; }
    public int EmployeesWithVouchersThisPeriod { get; set; }
    public IReadOnlyList<VoucherResponse> RecentVouchers { get; set; } = new List<VoucherResponse>();
}
