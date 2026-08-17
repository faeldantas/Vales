using Microsoft.EntityFrameworkCore;
using Vales.Application.Interfaces.Repositories;
using Vales.Domain.Entities;
using Vales.Infrastructure.Persistence.Context;

namespace Vales.Infrastructure.Persistence.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly ValesDbContext _context;

    public EmployeeRepository(ValesDbContext context)
    {
        _context = context;
    }

    public async Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync(
        bool? activeOnly = null,
        string? search = null,
        string? position = null,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyFilters(_context.Employees.AsNoTracking(), activeOnly, search, position);
        return await query.OrderBy(e => e.Name).ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Employee> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        bool? activeOnly = null,
        string? search = null,
        string? position = null,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyFilters(_context.Employees.AsNoTracking(), activeOnly, search, position);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(e => e.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<string>> GetDistinctPositionsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AsNoTracking()
            .Select(e => e.Position)
            .Distinct()
            .OrderBy(p => p)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountAsync(bool? activeOnly = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Employees.AsNoTracking();
        if (activeOnly.HasValue)
        {
            query = query.Where(e => e.Active == activeOnly.Value);
        }
        return await query.CountAsync(cancellationToken);
    }

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await _context.Employees.AddAsync(employee, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Employees.AnyAsync(e => e.Id == id, cancellationToken);
    }

    private static IQueryable<Employee> ApplyFilters(IQueryable<Employee> query, bool? activeOnly, string? search, string? position)
    {
        if (activeOnly.HasValue)
        {
            query = query.Where(e => e.Active == activeOnly.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var cleanSearch = search.Trim().ToLower();
            query = query.Where(e => e.Name.ToLower().Contains(cleanSearch) || e.Phone.Contains(cleanSearch));
        }

        if (!string.IsNullOrWhiteSpace(position))
        {
            var cleanPosition = position.Trim().ToLower();
            query = query.Where(e => e.Position.ToLower() == cleanPosition);
        }

        return query;
    }
}