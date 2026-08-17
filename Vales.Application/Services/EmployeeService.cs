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
        var baseSalary = request.BaseSalary ?? DomainConstants.DefaultBaseSalary;
        var employee = new Employee(request.Name, request.Position, request.Phone, baseSalary);
        await _employeeRepository.AddAsync(employee, cancellationToken);

        return MapToResponse(employee, 0m);
    }

    public async Task<EmployeeResponse> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Funcionário", id);

        employee.Update(request.Name, request.Position, request.Phone, request.BaseSalary);
        await _employeeRepository.UpdateAsync(employee, cancellationToken);

        var spent = await _voucherRepository.GetCurrentOpenPeriodSpentByEmployeeIdAsync(id, cancellationToken);
        return MapToResponse(employee, spent);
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

    public async Task<EmployeeResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Funcionário", id);

        var spent = await _voucherRepository.GetCurrentOpenPeriodSpentByEmployeeIdAsync(id, cancellationToken);
        return MapToResponse(employee, spent);
    }

    public async Task<PagedResult<EmployeeResponse>> GetPagedAsync(
        EmployeeFilter filter,
        CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await _employeeRepository.GetPagedAsync(
            filter.Page,
            filter.PageSize,
            filter.ActiveOnly,
            filter.Search,
            filter.Position,
            cancellationToken);

        var responses = new List<EmployeeResponse>();
        foreach (var employee in items)
        {
            var spent = await _voucherRepository.GetCurrentOpenPeriodSpentByEmployeeIdAsync(employee.Id, cancellationToken);
            responses.Add(MapToResponse(employee, spent));
        }

        return new PagedResult<EmployeeResponse>(responses, totalCount, filter.Page, filter.PageSize);
    }

    public async Task<IReadOnlyList<string>> GetPositionsAsync(CancellationToken cancellationToken = default)
    {
        return await _employeeRepository.GetDistinctPositionsAsync(cancellationToken);
    }

    public async Task<EmployeeBalanceResponse> GetBalanceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Funcionário", id);

        var totalSpent = await _voucherRepository.GetCurrentOpenPeriodSpentByEmployeeIdAsync(id, cancellationToken);
        var availableBalance = Math.Max(0m, DomainConstants.MaxMonthlyVoucherLimit - totalSpent);

        return new EmployeeBalanceResponse(
            employee.Id,
            employee.Name,
            employee.BaseSalary,
            employee.FortnightAdvance,
            DomainConstants.MaxMonthlyVoucherLimit,
            totalSpent,
            availableBalance
        );
    }

    private static EmployeeResponse MapToResponse(Employee employee, decimal currentMonthSpent)
    {
        var available = Math.Max(0m, DomainConstants.MaxMonthlyVoucherLimit - currentMonthSpent);
        return new EmployeeResponse(
            employee.Id,
            employee.Name,
            employee.Position,
            employee.Phone,
            employee.BaseSalary,
            employee.FortnightAdvance,
            employee.Active,
            currentMonthSpent,
            available,
            employee.CreatedAt,
            employee.UpdatedAt
        );
    }
}
