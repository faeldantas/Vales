using Vales.Application.DTOs.Common;
using Vales.Application.DTOs.Employee;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Constants;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Application.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IVoucherRepository _voucherRepository;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        IVoucherRepository voucherRepository)
    {
        _employeeRepository = employeeRepository;
        _voucherRepository = voucherRepository;
    }

    public async Task<EmployeeResponse> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var employee = new Employee(request.Name, request.Position, request.Phone);
        await _employeeRepository.AddAsync(employee, cancellationToken);

        return MapToResponse(employee, currentMonthSpent: 0m);
    }

    public async Task<EmployeeResponse> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Funcionário", id);

        employee.Update(request.Name, request.Position, request.Phone);
        await _employeeRepository.UpdateAsync(employee, cancellationToken);

        var spent = await _voucherRepository.GetCurrentOpenPeriodSpentByEmployeeIdAsync(id, cancellationToken);
        return MapToResponse(employee, spent);
    }

    public async Task<EmployeeResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Funcionário", id);

        var spent = await _voucherRepository.GetCurrentOpenPeriodSpentByEmployeeIdAsync(id, cancellationToken);
        return MapToResponse(employee, spent);
    }

    public async Task<PagedResult<EmployeeResponse>> GetPagedAsync(EmployeeFilter filter, CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _employeeRepository.GetPagedAsync(
            filter.Page,
            filter.PageSize,
            filter.ActiveOnly,
            filter.Search,
            filter.Position,
            cancellationToken);

        var responseList = new List<EmployeeResponse>(items.Count);
        foreach (var employee in items)
        {
            var spent = await _voucherRepository.GetCurrentOpenPeriodSpentByEmployeeIdAsync(employee.Id, cancellationToken);
            responseList.Add(MapToResponse(employee, spent));
        }

        return new PagedResult<EmployeeResponse>(responseList, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<IReadOnlyList<string>> GetPositionsAsync(CancellationToken cancellationToken = default)
    {
        return await _employeeRepository.GetDistinctPositionsAsync(cancellationToken);
    }

    public async Task<EmployeeBalanceResponse> GetBalanceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Funcionário", id);

        var spent = await _voucherRepository.GetCurrentOpenPeriodSpentByEmployeeIdAsync(id, cancellationToken);
        var openVouchers = await _voucherRepository.GetOpenVouchersByEmployeeIdAsync(id, cancellationToken);

        var maxLimit = DomainConstants.MaxMonthlyVoucherLimit;
        var available = Math.Max(0m, maxLimit - spent);

        return new EmployeeBalanceResponse
        {
            EmployeeId = employee.Id,
            EmployeeName = employee.Name,
            Position = employee.Position,
            MaxLimit = maxLimit,
            TotalSpent = spent,
            AvailableBalance = available,
            OpenVouchersCount = openVouchers.Count
        };
    }

    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Funcionário", id);

        employee.Deactivate();
        await _employeeRepository.UpdateAsync(employee, cancellationToken);
    }

    public async Task ActivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Funcionário", id);

        employee.Activate();
        await _employeeRepository.UpdateAsync(employee, cancellationToken);
    }

    private static EmployeeResponse MapToResponse(Employee employee, decimal currentMonthSpent)
    {
        var maxLimit = DomainConstants.MaxMonthlyVoucherLimit;
        var available = Math.Max(0m, maxLimit - currentMonthSpent);

        return new EmployeeResponse
        {
            Id = employee.Id,
            Name = employee.Name,
            Position = employee.Position,
            Phone = employee.Phone,
            Active = employee.Active,
            CurrentMonthSpent = currentMonthSpent,
            AvailableBalance = available,
            CreatedAt = employee.CreatedAt,
            UpdatedAt = employee.UpdatedAt
        };
    }
}
