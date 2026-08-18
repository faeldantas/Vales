using Vales.Domain.Entities;

namespace Vales.Application.Interfaces.Repositories;

public interface ITableRepository
{
    Task<RestaurantTable?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<RestaurantTable?> GetByNumberAsync(int tableNumber, CancellationToken cancellationToken = default);
    Task<RestaurantTable?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RestaurantTable>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RestaurantTable>> GetByZoneAsync(string zone, bool activeOnly = true, CancellationToken cancellationToken = default);
    Task AddAsync(RestaurantTable table, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<RestaurantTable> tables, CancellationToken cancellationToken = default);
    Task UpdateAsync(RestaurantTable table, CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(CancellationToken cancellationToken = default);
}
