using Microsoft.EntityFrameworkCore;
using Vales.Application.Interfaces.Repositories;
using Vales.Domain.Entities;
using Vales.Infrastructure.Persistence.Context;

namespace Vales.Infrastructure.Persistence.Repositories;

public class VoucherRepository : IVoucherRepository
{
    private readonly ValesDbContext _context;

    public VoucherRepository(ValesDbContext context)
    {
        _context = context;
    }

    public async Task<Voucher?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Vouchers
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<Voucher?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Vouchers
            .Include(v => v.Employee)
            .Include(v => v.Items)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);
    }

    public async Task<(IReadOnlyList<Voucher> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        Guid? employeeId = null,
        bool? isClosed = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Vouchers
            .AsNoTracking()
            .Include(v => v.Employee)
            .Include(v => v.Items)
            .AsQueryable();

        if (employeeId.HasValue)
        {
            query = query.Where(v => v.EmployeeId == employeeId.Value);
        }

        if (isClosed.HasValue)
        {
            query = query.Where(v => v.IsClosed == isClosed.Value);
        }

        if (startDate.HasValue)
        {
            query = query.Where(v => v.IssueDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(v => v.IssueDate <= endDate.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(v => v.IssueDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<IReadOnlyList<Voucher>> GetOpenVouchersByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        return await _context.Vouchers
            .AsNoTracking()
            .Include(v => v.Employee)
            .Include(v => v.Items)
            .Where(v => v.EmployeeId == employeeId && !v.IsClosed)
            .OrderByDescending(v => v.IssueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Voucher>> GetAllOpenVouchersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Vouchers
            .Include(v => v.Employee)
            .Include(v => v.Items)
            .Where(v => !v.IsClosed)
            .OrderBy(v => v.IssueDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<decimal> GetCurrentOpenPeriodSpentByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        // Load active/open vouchers with their items for this employee
        var openVouchers = await _context.Vouchers
            .Where(v => v.EmployeeId == employeeId && !v.IsClosed)
            .Include(v => v.Items)
            .ToListAsync(cancellationToken);

        return openVouchers.Sum(v => v.NetTotal);
    }

    public async Task<IReadOnlyList<Voucher>> GetRecentVouchersAsync(int count = 10, CancellationToken cancellationToken = default)
    {
        return await _context.Vouchers
            .AsNoTracking()
            .Include(v => v.Employee)
            .Include(v => v.Items)
            .OrderByDescending(v => v.IssueDate)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountOpenVouchersAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Vouchers.CountAsync(v => !v.IsClosed, cancellationToken);
    }

    public async Task<decimal> GetTotalOpenAmountAsync(CancellationToken cancellationToken = default)
    {
        var openVouchers = await _context.Vouchers
            .Where(v => !v.IsClosed)
            .Include(v => v.Items)
            .ToListAsync(cancellationToken);

        return openVouchers.Sum(v => v.NetTotal);
    }

    public async Task AddAsync(Voucher voucher, CancellationToken cancellationToken = default)
    {
        await _context.Vouchers.AddAsync(voucher, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Voucher voucher, CancellationToken cancellationToken = default)
    {
        _context.Vouchers.Update(voucher);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateRangeAsync(IEnumerable<Voucher> vouchers, CancellationToken cancellationToken = default)
    {
        _context.Vouchers.UpdateRange(vouchers);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
