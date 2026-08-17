using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vales.Application.DTOs.Dashboard;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Constants;

namespace Vales.API.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Policy = Permissions.DashboardRead)]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("metrics")]
    [ProducesResponseType(typeof(DashboardMetricsResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMetrics(CancellationToken cancellationToken)
    {
        var metrics = await _dashboardService.GetMetricsAsync(cancellationToken);
        return Ok(metrics);
    }
}
