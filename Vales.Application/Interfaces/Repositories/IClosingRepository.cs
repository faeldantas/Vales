using Vales.Domain.Entities;

namespace Vales.Application.Interfaces.Repositories;

public interface IClosingRepository
{
    Task<MonthlyClosing?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<MonthlyClosing> Items, int TotalCount)> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<MonthlyClosing?> GetByYearMonthAsync(int year, int month, CancellationToken cancellationToken = default);
    Task<bool> ExistsForYearMonthAsync(int year, int month, CancellationToken cancellationToken = default);
    Task AddAsync(MonthlyClosing closing, CancellationToken cancellationToken = default);
}
