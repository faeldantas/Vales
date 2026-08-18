using Vales.Application.DTOs.Reservation;

namespace Vales.Application.Interfaces.Services;

public interface IReservationService
{
    Task<IReadOnlyList<ReservationResponse>> GetReservationsAsync(
        ReservationFilter filter,
        CancellationToken cancellationToken = default);

    Task<DayReservationsSummaryResponse> GetSummaryAsync(
        string? dateStr,
        CancellationToken cancellationToken = default);

    Task<ReservationResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RestaurantTableResponse>> GetTablesAsync(
        bool activeOnly = true,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TableAvailabilityResponse>> GetTablesAvailabilityAsync(
        string? dateStr,
        string? timeStr,
        CancellationToken cancellationToken = default);

    Task<ReservationResponse> CreateAsync(
        CreateReservationRequest request,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    Task<ReservationResponse> UpdateAsync(
        Guid id,
        UpdateReservationRequest request,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    Task<ReservationResponse> UpdateStatusAsync(
        Guid id,
        UpdateReservationStatusRequest request,
        Guid? userId = null,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid id,
        Guid? userId = null,
        CancellationToken cancellationToken = default);
}
