using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vales.Application.DTOs.Common;
using Vales.Application.DTOs.Voucher;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Constants;

namespace Vales.API.Controllers;

[ApiController]
[Route("api/vouchers")]
public class VouchersController : ControllerBase
{
    private readonly IVoucherService _voucherService;

    public VouchersController(IVoucherService voucherService)
    {
        _voucherService = voucherService;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.VoucherRead)]
    [ProducesResponseType(typeof(PagedResult<VoucherResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged([FromQuery] VoucherFilter filter, CancellationToken cancellationToken)
    {
        var result = await _voucherService.GetPagedAsync(filter, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(VoucherResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var result = await _voucherService.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpGet("employee/{employeeId:guid}")]
    [Authorize]
    [ProducesResponseType(typeof(IReadOnlyList<VoucherResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOpenByEmployee([FromRoute] Guid employeeId, CancellationToken cancellationToken)
    {
        var result = await _voucherService.GetOpenVouchersByEmployeeIdAsync(employeeId, cancellationToken);
        return Ok(result);
    }

    [HttpGet("summary")]
    [Authorize(Policy = Permissions.VoucherRead)]
    [ProducesResponseType(typeof(VoucherSummaryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await _voucherService.GetSummaryAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.VoucherCreate)]
    [ProducesResponseType(typeof(VoucherResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateVoucherRequest request, CancellationToken cancellationToken)
    {
        var result = await _voucherService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}
