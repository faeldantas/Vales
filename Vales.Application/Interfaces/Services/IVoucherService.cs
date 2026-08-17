using Vales.Application.DTOs.Common;
using Vales.Application.DTOs.Voucher;

namespace Vales.Application.Interfaces.Services;

public interface IVoucherService
{
    Task<VoucherResponse> CreateAsync(CreateVoucherRequest request, CancellationToken cancellationToken = default);
    Task<VoucherResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<VoucherResponse>> GetPagedAsync(VoucherFilter filter, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VoucherResponse>> GetOpenVouchersByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<VoucherSummaryResponse> GetSummaryAsync(CancellationToken cancellationToken = default);
}
