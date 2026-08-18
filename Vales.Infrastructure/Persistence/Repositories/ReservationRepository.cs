using Microsoft.EntityFrameworkCore;
using Vales.Application.Interfaces.Repositories;
using Vales.Domain.Entities;
using Vales.Infrastructure.Persistence.Context;

namespace Vales.Infrastructure.Persistence.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly ValesDbContext _context;

    public ReservationRepository(ValesDbContext context)
    {
        _context = context;
    }

    public async Task<TableReservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<TableReservation?> GetByIdWithTableAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations
            .Include(r => r.RestaurantTable)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<TableReservation>> GetByDateAsync(
        DateOnly date,
        string? status = null,
        string? zone = null,
        Guid? tableId = null,
        string? search = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Reservations
            .AsNoTracking()
            .Include(r => r.RestaurantTable)
            .Where(r => r.ReservationDate == date);

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(zone))
        {
            query = query.Where(r => r.Zone == zone);
        }

        if (tableId.HasValue)
        {
            query = query.Where(r => r.RestaurantTableId == tableId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.Trim().ToLower();
            query = query.Where(r =>
                r.CustomerName.ToLower().Contains(searchLower) ||
                r.CustomerPhone.Contains(searchLower) ||
                (r.SpecialRequests != null && r.SpecialRequests.ToLower().Contains(searchLower)));
        }

        return await query
            .OrderBy(r => r.ReservationTime)
            .ThenBy(r => r.CustomerName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TableReservation>> GetUpcomingAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return await _context.Reservations
            .AsNoTracking()
            .Include(r => r.RestaurantTable)
            .Where(r => r.ReservationDate >= today && r.Status != ReservationStatuses.Cancelled)
            .OrderBy(r => r.ReservationDate)
            .ThenBy(r => r.ReservationTime)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<TableReservation?> GetActiveConflictForTableAsync(
        Guid tableId,
        DateOnly date,
        TimeSpan time,
        TimeSpan duration,
        Guid? excludeReservationId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Reservations
            .AsNoTracking()
            .Where(r =>
                r.RestaurantTableId == tableId &&
                r.ReservationDate == date &&
                r.Status != ReservationStatuses.Cancelled &&
                r.Status != ReservationStatuses.NoShow);

        if (excludeReservationId.HasValue)
        {
            query = query.Where(r => r.Id != excludeReservationId.Value);
        }

        var candidates = await query.ToListAsync(cancellationToken);

        return candidates.FirstOrDefault(r => (r.ReservationTime - time).Duration() < duration);
    }

    public async Task<TableReservation?> GetActiveConflictForExclusiveZoneAsync(
        string zone,
        DateOnly date,
        TimeSpan time,
        TimeSpan duration,
        Guid? excludeReservationId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Reservations
            .AsNoTracking()
            .Where(r =>
                r.Zone == zone &&
                r.ReservationDate == date &&
                r.Status != ReservationStatuses.Cancelled &&
                r.Status != ReservationStatuses.NoShow);

        if (excludeReservationId.HasValue)
        {
            query = query.Where(r => r.Id != excludeReservationId.Value);
        }

        var candidates = await query.ToListAsync(cancellationToken);

        return candidates.FirstOrDefault(r => (r.ReservationTime - time).Duration() < duration);
    }

    public async Task AddAsync(TableReservation reservation, CancellationToken cancellationToken = default)
    {
        await _context.Reservations.AddAsync(reservation, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<TableReservation> reservations, CancellationToken cancellationToken = default)
    {
        await _context.Reservations.AddRangeAsync(reservations, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(TableReservation reservation, CancellationToken cancellationToken = default)
    {
        _context.Reservations.Update(reservation);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(TableReservation reservation, CancellationToken cancellationToken = default)
    {
        _context.Reservations.Remove(reservation);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> AnyAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Reservations.AnyAsync(cancellationToken);
    }
}
