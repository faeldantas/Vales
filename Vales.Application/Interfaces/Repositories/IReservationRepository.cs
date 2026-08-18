using Vales.Domain.Entities;

namespace Vales.Application.Interfaces.Repositories;

public interface IReservationRepository
{
    Task<TableReservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TableReservation?> GetByIdWithTableAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TableReservation>> GetByDateAsync(
        DateOnly date,
        string? status = null,
        string? zone = null,
        Guid? tableId = null,
        string? search = null,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TableReservation>> GetUpcomingAsync(int count = 10, CancellationToken cancellationToken = default);
    Task<TableReservation?> GetActiveConflictForTableAsync(
        Guid tableId,
        DateOnly date,
        TimeSpan time,
        TimeSpan duration,
        Guid? excludeReservationId = null,
        CancellationToken cancellationToken = default);
    Task<TableReservation?> GetActiveConflictForExclusiveZoneAsync(
        string zone,
        DateOnly date,
        TimeSpan time,
        TimeSpan duration,
        Guid? excludeReservationId = null,
        CancellationToken cancellationToken = default);
    Task AddAsync(TableReservation reservation, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<TableReservation> reservations, CancellationToken cancellationToken = default);
    Task UpdateAsync(TableReservation reservation, CancellationToken cancellationToken = default);
    Task DeleteAsync(TableReservation reservation, CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(CancellationToken cancellationToken = default);
}
