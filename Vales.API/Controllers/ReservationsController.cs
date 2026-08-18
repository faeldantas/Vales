using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Vales.Application.DTOs.Reservation;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Constants;

namespace Vales.API.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _reservationService;

    public ReservationsController(IReservationService reservationService)
    {
        _reservationService = reservationService;
    }

    [HttpGet]
    [Authorize(Policy = Permissions.ReservationRead)]
    [ProducesResponseType(typeof(IReadOnlyList<ReservationResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReservations(
        [FromQuery] ReservationFilter filter,
        CancellationToken cancellationToken)
    {
        var result = await _reservationService.GetReservationsAsync(filter, cancellationToken);
        return Ok(result);
    }

    [HttpGet("summary")]
    [Authorize(Policy = Permissions.ReservationRead)]
    [ProducesResponseType(typeof(DayReservationsSummaryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(
        [FromQuery] string? date,
        CancellationToken cancellationToken)
    {
        var result = await _reservationService.GetSummaryAsync(date, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = Permissions.ReservationRead)]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _reservationService.GetByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Policy = Permissions.ReservationCreate)]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var result = await _reservationService.CreateAsync(request, userId, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permissions.ReservationUpdate)]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        [FromRoute] Guid id,
        [FromBody] UpdateReservationRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var result = await _reservationService.UpdateAsync(id, request, userId, cancellationToken);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Policy = Permissions.ReservationUpdate)]
    [ProducesResponseType(typeof(ReservationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateStatus(
        [FromRoute] Guid id,
        [FromBody] UpdateReservationStatusRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        var result = await _reservationService.UpdateStatusAsync(id, request, userId, cancellationToken);
        return Ok(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.ReservationDelete)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();
        await _reservationService.DeleteAsync(id, userId, cancellationToken);
        return NoContent();
    }

    [HttpGet("/api/tables")]
    [Authorize(Policy = Permissions.ReservationRead)]
    [ProducesResponseType(typeof(IReadOnlyList<RestaurantTableResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTables(
        [FromQuery] bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var result = await _reservationService.GetTablesAsync(activeOnly, cancellationToken);
        return Ok(result);
    }

    [HttpGet("/api/tables/availability")]
    [Authorize(Policy = Permissions.ReservationRead)]
    [ProducesResponseType(typeof(IReadOnlyList<TableAvailabilityResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTablesAvailability(
        [FromQuery] string? date,
        [FromQuery] string? time,
        CancellationToken cancellationToken = default)
    {
        var result = await _reservationService.GetTablesAvailabilityAsync(date, time, cancellationToken);
        return Ok(result);
    }

    private Guid? GetCurrentUserId()
    {
        var idClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User.FindFirst("sub")?.Value;

        return Guid.TryParse(idClaim, out var id) ? id : null;
    }
}
