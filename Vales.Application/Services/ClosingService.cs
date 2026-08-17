using Vales.Application.DTOs.Closing;
using Vales.Application.DTOs.Common;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Constants;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Application.Services;

public class ClosingService : IClosingService
{
    private readonly IClosingRepository _closingRepository;
    private readonly IVoucherRepository _voucherRepository;
    private readonly IUserRepository _userRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public ClosingService(
        IClosingRepository closingRepository,
        IVoucherRepository voucherRepository,
        IUserRepository userRepository,
        IEmployeeRepository employeeRepository)
    {
        _closingRepository = closingRepository;
        _voucherRepository = voucherRepository;
        _userRepository = userRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<ClosingPreviewResponse> GetCurrentPreviewAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var (year, month) = CalculatePeriod(now);

        var employees = await _employeeRepository.GetAllAsync(activeOnly: true, cancellationToken: cancellationToken);
        var openVouchers = await _voucherRepository.GetAllOpenVouchersAsync(cancellationToken);

        var vouchersByEmployee = openVouchers
            .GroupBy(v => v.EmployeeId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var employeePreviews = new List<ClosingEmployeePreviewResponse>();
        decimal totalBaseSalary = 0m;
        decimal totalAmountToDeduct = 0m;
        decimal totalAdvanceAmount = 0m;
        decimal totalFinalPaymentAmount = 0m;
        int employeesWithDeductionCount = 0;

        foreach (var employee in employees.OrderBy(e => e.Name))
        {
            var empVouchers = vouchersByEmployee.GetValueOrDefault(employee.Id) ?? new List<Voucher>();
            var totalSpent = empVouchers.Sum(v => v.NetTotal);
            var advanceAmount = employee.FortnightAdvance; // 50% pago no dia 20 (ex: 810)
            var finalPayment = Math.Max(0m, advanceAmount - totalSpent); // Pago no dia 05 subtraindo vales
            var netSalary = advanceAmount + finalPayment;

            totalBaseSalary += employee.BaseSalary;
            totalAmountToDeduct += totalSpent;
            totalAdvanceAmount += advanceAmount;
            totalFinalPaymentAmount += finalPayment;

            if (totalSpent > 0)
            {
                employeesWithDeductionCount++;
            }

            employeePreviews.Add(new ClosingEmployeePreviewResponse(
                employee.Id,
                employee.Name,
                employee.Position,
                employee.Phone,
                employee.BaseSalary,
                advanceAmount,
                totalSpent,
                finalPayment,
                netSalary,
                empVouchers.Count
            ));
        }

        var totalNetPayroll = totalAdvanceAmount + totalFinalPaymentAmount;

        return new ClosingPreviewResponse(
            year,
            month,
            totalBaseSalary,
            totalAdvanceAmount,
            totalAmountToDeduct,
            totalFinalPaymentAmount,
            totalNetPayroll,
            employees.Count,
            employeesWithDeductionCount,
            openVouchers.Count,
            employeePreviews
        );
    }

    public async Task<ClosingResponse> ExecuteClosingAsync(
        ExecuteClosingRequest request,
        Guid closedByUserId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByIdAsync(closedByUserId, cancellationToken)
            ?? throw new EntityNotFoundException("Usuário", closedByUserId);

        var alreadyExists = await _closingRepository.ExistsForYearMonthAsync(request.Year, request.Month, cancellationToken);
        if (alreadyExists)
        {
            throw new BusinessValidationException($"Já existe um fechamento consolidado para a competência {request.Month:D2}/{request.Year}.");
        }

        var employees = await _employeeRepository.GetAllAsync(activeOnly: true, cancellationToken: cancellationToken);
        if (employees.Count == 0)
        {
            throw new BusinessValidationException("Não existem funcionários ativos para realizar o fechamento da folha.");
        }

        var openVouchers = await _voucherRepository.GetAllOpenVouchersAsync(cancellationToken);
        var vouchersByEmployee = openVouchers
            .GroupBy(v => v.EmployeeId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var closing = new MonthlyClosing(request.Year, request.Month, closedByUserId, request.Notes);

        foreach (var employee in employees.OrderBy(e => e.Name))
        {
            var empVouchers = vouchersByEmployee.GetValueOrDefault(employee.Id) ?? new List<Voucher>();
            var totalSpent = empVouchers.Sum(v => v.NetTotal);
            var advanceAmount = employee.FortnightAdvance;

            closing.AddItem(
                employee.Id,
                employee.Name,
                employee.Position,
                employee.Phone,
                employee.BaseSalary,
                advanceAmount,
                totalSpent,
                empVouchers.Count
            );
        }

        // Close each voucher and link to closing
        if (openVouchers.Count > 0)
        {
            foreach (var voucher in openVouchers)
            {
                voucher.MarkAsClosed(closing.Id);
            }
            await _voucherRepository.UpdateRangeAsync(openVouchers, cancellationToken);
        }

        await _closingRepository.AddAsync(closing, cancellationToken);

        return MapToResponse(closing, user.FullName);
    }

    public async Task<ClosingResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var closing = await _closingRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Fechamento Mensal", id);

        var user = await _userRepository.GetByIdAsync(closing.ClosedByUserId, cancellationToken);
        var userName = user?.FullName ?? closing.ClosedByUser?.FullName ?? "Sistema";

        return MapToResponse(closing, userName);
    }

    public async Task<PagedResult<ClosingSummaryResponse>> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _closingRepository.GetPagedAsync(page, pageSize, cancellationToken);

        var responses = items.Select(c =>
        {
            var userName = c.ClosedByUser?.FullName ?? "Sistema";
            return new ClosingSummaryResponse(
                c.Id,
                c.Year,
                c.Month,
                c.ClosingDate,
                c.ClosedByUserId,
                userName,
                c.TotalBaseSalary,
                c.TotalAdvanceAmount,
                c.TotalAmountDeducted,
                c.TotalFinalPaymentAmount,
                c.TotalNetPayroll,
                c.TotalEmployeesCount,
                c.TotalEmployeesWithDeductionsCount,
                c.Notes
            );
        }).ToList();

        return new PagedResult<ClosingSummaryResponse>(responses, totalCount, page, pageSize);
    }

    private static (int Year, int Month) CalculatePeriod(DateTime date)
    {
        if (date.Day <= DomainConstants.DefaultClosingDay)
        {
            var prevMonth = date.AddMonths(-1);
            return (prevMonth.Year, prevMonth.Month);
        }

        return (date.Year, date.Month);
    }

    private static ClosingResponse MapToResponse(MonthlyClosing closing, string closedByUserName)
    {
        var items = closing.Items.Select(i => new ClosingItemResponse(
            i.Id,
            i.EmployeeId,
            i.EmployeeName,
            i.EmployeePosition,
            i.EmployeePhone,
            i.BaseSalary,
            i.AdvanceAmount,
            i.TotalAmount,
            i.FinalPaymentAmount,
            i.TotalNetSalary,
            i.VouchersCount
        )).ToList();

        return new ClosingResponse(
            closing.Id,
            closing.Year,
            closing.Month,
            closing.ClosingDate,
            closing.ClosedByUserId,
            closedByUserName,
            closing.TotalBaseSalary,
            closing.TotalAdvanceAmount,
            closing.TotalAmountDeducted,
            closing.TotalFinalPaymentAmount,
            closing.TotalNetPayroll,
            closing.TotalEmployeesCount,
            closing.TotalEmployeesWithDeductionsCount,
            closing.Notes,
            items
        );
    }
}
