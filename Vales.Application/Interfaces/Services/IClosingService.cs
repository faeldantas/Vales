using Vales.Application.DTOs.Closing;
using Vales.Application.DTOs.Common;

namespace Vales.Application.Interfaces.Services;

public interface IClosingService
{
    Task<ClosingPreviewResponse> GetCurrentPreviewAsync(CancellationToken cancellationToken = default);
    Task<ClosingResponse> ExecuteClosingAsync(ExecuteClosingRequest request, Guid closedByUserId, CancellationToken cancellationToken = default);
    Task<PagedResult<ClosingSummaryResponse>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ClosingResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
