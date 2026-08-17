using Microsoft.EntityFrameworkCore;
using Vales.Application.Interfaces.Repositories;
using Vales.Domain.Entities;
using Vales.Infrastructure.Persistence.Context;

namespace Vales.Infrastructure.Persistence.Repositories;

public class ClosingRepository : IClosingRepository
{
    private readonly ValesDbContext _context;

    public ClosingRepository(ValesDbContext context)
    {
        _context = context;
    }

    public async Task<MonthlyClosing?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.MonthlyClosings
            .Include(c => c.ClosedByUser)
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<MonthlyClosing> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.MonthlyClosings
            .AsNoTracking()
            .Include(c => c.ClosedByUser)
            .OrderByDescending(c => c.Year)
            .ThenByDescending(c => c.Month);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<MonthlyClosing?> GetByYearMonthAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        return await _context.MonthlyClosings
            .Include(c => c.ClosedByUser)
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.Year == year && c.Month == month, cancellationToken);
    }

    public async Task<bool> ExistsForYearMonthAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        return await _context.MonthlyClosings
            .AnyAsync(c => c.Year == year && c.Month == month, cancellationToken);
    }

    public async Task AddAsync(MonthlyClosing closing, CancellationToken cancellationToken = default)
    {
        await _context.MonthlyClosings.AddAsync(closing, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
