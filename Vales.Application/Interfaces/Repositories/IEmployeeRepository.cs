using Vales.Domain.Entities;

namespace Vales.Application.Interfaces.Repositories;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Employee>> GetAllAsync(bool? activeOnly = null, string? search = null, string? position = null, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, bool? activeOnly = null, string? search = null, string? position = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetDistinctPositionsAsync(CancellationToken cancellationToken = default);
    Task<int> CountAsync(bool? activeOnly = null, CancellationToken cancellationToken = default);
    Task AddAsync(Employee employee, CancellationToken cancellationToken = default);
    Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
