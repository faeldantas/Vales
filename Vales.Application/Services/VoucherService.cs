using Vales.Application.DTOs.Common;
using Vales.Application.DTOs.Voucher;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Constants;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Application.Services;

public class VoucherService : IVoucherService
{
    private readonly IVoucherRepository _voucherRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public VoucherService(
        IVoucherRepository voucherRepository,
        IEmployeeRepository employeeRepository)
    {
        _voucherRepository = voucherRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<VoucherResponse> CreateAsync(CreateVoucherRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Items == null || request.Items.Count == 0)
            throw new BusinessValidationException("O vale deve possuir pelo menos um item.");

        var employee = await _employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken)
            ?? throw new EntityNotFoundException("Funcionário", request.EmployeeId);

        if (!employee.Active)
            throw new BusinessValidationException("Funcionários inativos não podem realizar lançamentos de vale.");

        // Calculate total amount for the new voucher
        decimal newVoucherGrossTotal = 0m;
        decimal newVoucherDiscountTotal = 0m;

        foreach (var itemReq in request.Items)
        {
            if (itemReq.Value <= 0)
                throw new BusinessValidationException($"O valor do item '{itemReq.ItemName}' deve ser maior que zero.");

            if (itemReq.Discount < 0)
                throw new BusinessValidationException($"O desconto do item '{itemReq.ItemName}' não pode ser negativo.");

            if (itemReq.Discount >= itemReq.Value)
                throw new BusinessValidationException($"O desconto do item '{itemReq.ItemName}' não pode ser igual ou superior ao valor do item.");

            newVoucherGrossTotal += itemReq.Value;
            newVoucherDiscountTotal += itemReq.Discount;
        }

        var newVoucherNetTotal = newVoucherGrossTotal - newVoucherDiscountTotal;

        // Check available limit in current open period
        var currentSpent = await _voucherRepository.GetCurrentOpenPeriodSpentByEmployeeIdAsync(employee.Id, cancellationToken);
        var maxLimit = DomainConstants.MaxMonthlyVoucherLimit;

        if (currentSpent + newVoucherNetTotal > maxLimit)
        {
            throw new VoucherLimitExceededException(newVoucherNetTotal, currentSpent, maxLimit);
        }

        var voucher = new Voucher(employee.Id, request.Notes);
        foreach (var itemReq in request.Items)
        {
            voucher.AddItem(itemReq.ItemName, itemReq.Description, itemReq.Value, itemReq.Discount);
        }

        await _voucherRepository.AddAsync(voucher, cancellationToken);

        return MapToResponse(voucher, employee);
    }

    public async Task<VoucherResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var voucher = await _voucherRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Vale", id);

        return MapToResponse(voucher, voucher.Employee);
    }

    public async Task<PagedResult<VoucherResponse>> GetPagedAsync(VoucherFilter filter, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _voucherRepository.GetPagedAsync(
            filter.Page,
            filter.PageSize,
            filter.EmployeeId,
            filter.IsClosed,
            filter.StartDate,
            filter.EndDate,
            cancellationToken);

        var list = items.Select(v => MapToResponse(v, v.Employee)).ToList();
        return new PagedResult<VoucherResponse>(list, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<IReadOnlyList<VoucherResponse>> GetOpenVouchersByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        var vouchers = await _voucherRepository.GetOpenVouchersByEmployeeIdAsync(employeeId, cancellationToken);
        return vouchers.Select(v => MapToResponse(v, v.Employee)).ToList();
    }

    public async Task<VoucherSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var openVouchers = await _voucherRepository.GetAllOpenVouchersAsync(cancellationToken);

        var openAmount = openVouchers.Sum(v => v.NetTotal);
        var openCount = openVouchers.Count;

        return new VoucherSummaryResponse
        {
            TotalVouchers = openCount,
            TotalGrossAmount = openVouchers.Sum(v => v.TotalValue),
            TotalDiscounts = openVouchers.Sum(v => v.TotalDiscount),
            TotalNetAmount = openAmount,
            OpenVouchersCount = openCount,
            OpenVouchersAmount = openAmount
        };
    }

    private static VoucherResponse MapToResponse(Voucher voucher, Employee? employee)
    {
        return new VoucherResponse
        {
            Id = voucher.Id,
            EmployeeId = voucher.EmployeeId,
            EmployeeName = employee?.Name ?? string.Empty,
            EmployeePosition = employee?.Position ?? string.Empty,
            IssueDate = voucher.IssueDate,
            Notes = voucher.Notes,
            IsClosed = voucher.IsClosed,
            ClosingId = voucher.ClosingId,
            TotalValue = voucher.TotalValue,
            TotalDiscount = voucher.TotalDiscount,
            NetTotal = voucher.NetTotal,
            Items = voucher.Items.Select(i => new VoucherItemResponse
            {
                Id = i.Id,
                ItemName = i.ItemName,
                Description = i.Description,
                Value = i.Value,
                Discount = i.Discount,
                NetValue = i.NetValue
            }).ToList()
        };
    }
}
