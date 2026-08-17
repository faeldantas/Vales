using Vales.Application.DTOs.Closing;
using Vales.Application.DTOs.Common;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Application.Services;

public class ClosingService : IClosingService
{
    private readonly IClosingRepository _closingRepository;
    private readonly IVoucherRepository _voucherRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public ClosingService(
        IClosingRepository closingRepository,
        IVoucherRepository voucherRepository,
        IEmployeeRepository employeeRepository)
    {
        _closingRepository = closingRepository;
        _voucherRepository = voucherRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<ClosingPreviewResponse> GetCurrentPreviewAsync(CancellationToken cancellationToken = default)
    {
        var openVouchers = await _voucherRepository.GetAllOpenVouchersAsync(cancellationToken);

        var employeeGroups = openVouchers
            .GroupBy(v => v.EmployeeId)
            .ToList();

        var employeePreviews = new List<ClosingEmployeePreviewResponse>();

        foreach (var group in employeeGroups)
        {
            var employee = group.First().Employee ?? await _employeeRepository.GetByIdAsync(group.Key, cancellationToken);
            var totalAmount = group.Sum(v => v.NetTotal);
            var count = group.Count();

            employeePreviews.Add(new ClosingEmployeePreviewResponse
            {
                EmployeeId = group.Key,
                EmployeeName = employee?.Name ?? "Desconhecido",
                EmployeePosition = employee?.Position ?? "Desconhecido",
                TotalAmountToDeduct = totalAmount,
                VouchersCount = count
            });
        }

        var now = DateTime.UtcNow;

        return new ClosingPreviewResponse
        {
            Year = now.Year,
            Month = now.Month,
            TotalAmountToDeduct = employeePreviews.Sum(e => e.TotalAmountToDeduct),
            TotalEmployeesCount = employeePreviews.Count,
            TotalVouchersCount = openVouchers.Count,
            Employees = employeePreviews.OrderBy(e => e.EmployeeName).ToList()
        };
    }

    public async Task<ClosingResponse> ExecuteClosingAsync(ExecuteClosingRequest request, Guid closedByUserId, CancellationToken cancellationToken = default)
    {
        var openVouchers = await _voucherRepository.GetAllOpenVouchersAsync(cancellationToken);
        if (openVouchers.Count == 0)
            throw new BusinessValidationException("Não existem vales em aberto para realizar o fechamento.");

        var alreadyExists = await _closingRepository.ExistsForYearMonthAsync(request.Year, request.Month, cancellationToken);
        if (alreadyExists)
            throw new BusinessValidationException($"Já existe um fechamento registrado para a competência {request.Month:D2}/{request.Year}.");

        var closing = new MonthlyClosing(request.Year, request.Month, closedByUserId, request.Notes);

        var employeeGroups = openVouchers.GroupBy(v => v.EmployeeId);

        foreach (var group in employeeGroups)
        {
            var employee = group.First().Employee ?? await _employeeRepository.GetByIdAsync(group.Key, cancellationToken);
            var empName = employee?.Name ?? "Desconhecido";
            var empPosition = employee?.Position ?? "Desconhecido";
            var totalAmount = group.Sum(v => v.NetTotal);
            var count = group.Count();

            closing.AddItem(group.Key, empName, empPosition, totalAmount, count);
        }

        foreach (var voucher in openVouchers)
        {
            voucher.MarkAsClosed(closing.Id);
        }

        await _closingRepository.AddAsync(closing, cancellationToken);
        await _voucherRepository.UpdateRangeAsync(openVouchers, cancellationToken);

        return MapToResponse(closing);
    }

    public async Task<PagedResult<ClosingSummaryResponse>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _closingRepository.GetPagedAsync(page, pageSize, cancellationToken);

        var list = items.Select(c => new ClosingSummaryResponse
        {
            Id = c.Id,
            Year = c.Year,
            Month = c.Month,
            ClosingDate = c.ClosingDate,
            ClosedByUserId = c.ClosedByUserId,
            ClosedByUserName = c.ClosedByUser?.FullName ?? c.ClosedByUser?.Username ?? "Sistema",
            TotalAmountDeducted = c.TotalAmountDeducted,
            TotalEmployeesCount = c.TotalEmployeesCount,
            Notes = c.Notes
        }).ToList();

        return new PagedResult<ClosingSummaryResponse>(list, totalCount, page, pageSize);
    }

    public async Task<ClosingResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var closing = await _closingRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Fechamento Mensal", id);

        return MapToResponse(closing);
    }

    private static ClosingResponse MapToResponse(MonthlyClosing closing)
    {
        return new ClosingResponse
        {
            Id = closing.Id,
            Year = closing.Year,
            Month = closing.Month,
            ClosingDate = closing.ClosingDate,
            ClosedByUserId = closing.ClosedByUserId,
            ClosedByUserName = closing.ClosedByUser?.FullName ?? closing.ClosedByUser?.Username ?? "Sistema",
            TotalAmountDeducted = closing.TotalAmountDeducted,
            TotalEmployeesCount = closing.TotalEmployeesCount,
            Notes = closing.Notes,
            Items = closing.Items.Select(i => new ClosingItemResponse
            {
                Id = i.Id,
                EmployeeId = i.EmployeeId,
                EmployeeName = i.EmployeeName,
                EmployeePosition = i.EmployeePosition,
                TotalAmount = i.TotalAmount,
                VouchersCount = i.VouchersCount
            }).ToList()
        };
    }
}
