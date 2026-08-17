using Vales.Application.DTOs.Dashboard;
using Vales.Application.DTOs.Voucher;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Services;

namespace Vales.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IVoucherRepository _voucherRepository;

    public DashboardService(
        IEmployeeRepository employeeRepository,
        IVoucherRepository voucherRepository)
    {
        _employeeRepository = employeeRepository;
        _voucherRepository = voucherRepository;
    }

    public async Task<DashboardMetricsResponse> GetMetricsAsync(CancellationToken cancellationToken = default)
    {
        var totalEmployees = await _employeeRepository.CountAsync(activeOnly: null, cancellationToken);
        var activeEmployees = await _employeeRepository.CountAsync(activeOnly: true, cancellationToken);
        var inactiveEmployees = totalEmployees - activeEmployees;

        var openVouchers = await _voucherRepository.GetAllOpenVouchersAsync(cancellationToken);
        var recentVouchers = await _voucherRepository.GetRecentVouchersAsync(5, cancellationToken);

        var openAmount = openVouchers.Sum(v => v.NetTotal);
        var openCount = openVouchers.Count;
        var avgVoucherValue = openCount > 0 ? Math.Round(openAmount / openCount, 2) : 0m;
        var distinctEmployeesWithVouchers = openVouchers.Select(v => v.EmployeeId).Distinct().Count();

        var recentResponses = recentVouchers.Select(v => new VoucherResponse
        {
            Id = v.Id,
            EmployeeId = v.EmployeeId,
            EmployeeName = v.Employee?.Name ?? string.Empty,
            EmployeePosition = v.Employee?.Position ?? string.Empty,
            IssueDate = v.IssueDate,
            Notes = v.Notes,
            IsClosed = v.IsClosed,
            ClosingId = v.ClosingId,
            TotalValue = v.TotalValue,
            TotalDiscount = v.TotalDiscount,
            NetTotal = v.NetTotal,
            Items = v.Items.Select(i => new VoucherItemResponse
            {
                Id = i.Id,
                ItemName = i.ItemName,
                Description = i.Description,
                Value = i.Value,
                Discount = i.Discount,
                NetValue = i.NetValue
            }).ToList()
        }).ToList();

        return new DashboardMetricsResponse
        {
            TotalEmployees = totalEmployees,
            ActiveEmployees = activeEmployees,
            InactiveEmployees = inactiveEmployees,
            CurrentPeriodTotalConsumed = openAmount,
            CurrentPeriodTotalVouchers = openCount,
            ProjectedPayrollDeduction = openAmount,
            AverageVoucherValue = avgVoucherValue,
            EmployeesWithVouchersThisPeriod = distinctEmployeesWithVouchers,
            RecentVouchers = recentResponses
        };
    }
}
