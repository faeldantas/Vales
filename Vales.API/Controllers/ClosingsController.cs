using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vales.Application.DTOs.Closing;
using Vales.Application.DTOs.Common;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Constants;

namespace Vales.API.Controllers;

[ApiController]
[Route("api/closings")]
[Authorize(Policy = Permissions.VoucherClose)]
public class ClosingsController : ControllerBase
{
    private readonly IClosingService _closingService;

    public ClosingsController(IClosingService closingService)
    {
        _closingService = closingService;
    }

    [HttpGet("current-preview")]
    [ProducesResponseType(typeof(ClosingPreviewResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrentPreview(CancellationToken cancellationToken)
    {
        var preview = await _closingService.GetCurrentPreviewAsync(cancellationToken);
        return Ok(preview);
    }

    [HttpPost("execute")]
    [ProducesResponseType(typeof(ClosingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ExecuteClosing([FromBody] ExecuteClosingRequest request, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var result = await _closingService.ExecuteClosingAsync(request, userId, cancellationToken);
        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ClosingSummaryResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await _closingService.GetPagedAsync(page, pageSize, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ClosingResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _closingService.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }
}
