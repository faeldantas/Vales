using Vales.Domain.Entities;

namespace Vales.Application.Interfaces.Repositories;

public interface IVoucherRepository
{
    Task<Voucher?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Voucher?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Voucher> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        Guid? employeeId = null,
        bool? isClosed = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Voucher>> GetOpenVouchersByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Voucher>> GetAllOpenVouchersAsync(CancellationToken cancellationToken = default);
    Task<decimal> GetCurrentOpenPeriodSpentByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Voucher>> GetRecentVouchersAsync(int count = 10, CancellationToken cancellationToken = default);
    Task<int> CountOpenVouchersAsync(CancellationToken cancellationToken = default);
    Task<decimal> GetTotalOpenAmountAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Voucher voucher, CancellationToken cancellationToken = default);
    Task UpdateAsync(Voucher voucher, CancellationToken cancellationToken = default);
    Task UpdateRangeAsync(IEnumerable<Voucher> vouchers, CancellationToken cancellationToken = default);
}
