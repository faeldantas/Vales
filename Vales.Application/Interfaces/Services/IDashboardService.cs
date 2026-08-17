using Vales.Application.DTOs.Dashboard;

namespace Vales.Application.Interfaces.Services;

public interface IDashboardService
{
    Task<DashboardMetricsResponse> GetMetricsAsync(CancellationToken cancellationToken = default);
}
