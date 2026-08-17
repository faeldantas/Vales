using Vales.Application.DTOs.Common;
using Vales.Application.DTOs.Employee;

namespace Vales.Application.Interfaces.Services;

public interface IEmployeeService
{
    Task<EmployeeResponse> CreateAsync(CreateEmployeeRequest request, CancellationToken cancellationToken = default);
    Task<EmployeeResponse> UpdateAsync(Guid id, UpdateEmployeeRequest request, CancellationToken cancellationToken = default);
    Task<EmployeeResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<EmployeeResponse>> GetPagedAsync(EmployeeFilter filter, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetPositionsAsync(CancellationToken cancellationToken = default);
    Task<EmployeeBalanceResponse> GetBalanceAsync(Guid id, CancellationToken cancellationToken = default);
    Task DeactivateAsync(Guid id, CancellationToken cancellationToken = default);
    Task ActivateAsync(Guid id, CancellationToken cancellationToken = default);
}
