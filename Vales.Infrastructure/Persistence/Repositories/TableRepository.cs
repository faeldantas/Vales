using Microsoft.EntityFrameworkCore;
using Vales.Application.Interfaces.Repositories;
using Vales.Domain.Entities;
using Vales.Infrastructure.Persistence.Context;

namespace Vales.Infrastructure.Persistence.Repositories;

public class TableRepository : ITableRepository
{
    private readonly ValesDbContext _context;

    public TableRepository(ValesDbContext context)
    {
        _context = context;
    }

    public async Task<RestaurantTable?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.RestaurantTables
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<RestaurantTable?> GetByNumberAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        return await _context.RestaurantTables
            .FirstOrDefaultAsync(t => t.TableNumber == tableNumber, cancellationToken);
    }

    public async Task<RestaurantTable?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return await _context.RestaurantTables
            .FirstOrDefaultAsync(t => t.Code == normalized, cancellationToken);
    }

    public async Task<IReadOnlyList<RestaurantTable>> GetAllAsync(bool activeOnly = false, CancellationToken cancellationToken = default)
    {
        var query = _context.RestaurantTables.AsNoTracking().AsQueryable();

        if (activeOnly)
        {
            query = query.Where(t => t.IsActive);
        }

        return await query.OrderBy(t => t.TableNumber).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RestaurantTable>> GetByZoneAsync(string zone, bool activeOnly = true, CancellationToken cancellationToken = default)
    {
        var query = _context.RestaurantTables.AsNoTracking().Where(t => t.Zone == zone);

        if (activeOnly)
        {
            query = query.Where(t => t.IsActive);
        }

        return await query.OrderBy(t => t.TableNumber).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(RestaurantTable table, CancellationToken cancellationToken = default)
    {
        await _context.RestaurantTables.AddAsync(table, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<RestaurantTable> tables, CancellationToken cancellationToken = default)
    {
        await _context.RestaurantTables.AddRangeAsync(tables, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(RestaurantTable table, CancellationToken cancellationToken = default)
    {
        _context.RestaurantTables.Update(table);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> AnyAsync(CancellationToken cancellationToken = default)
    {
        return await _context.RestaurantTables.AnyAsync(cancellationToken);
    }
}
