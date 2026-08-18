using System.Globalization;
using Vales.Application.DTOs.Reservation;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Constants;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Application.Services;

public class ReservationService : IReservationService
{
    private static readonly TimeSpan DefaultReservationDuration = TimeSpan.FromHours(2);
    private static readonly string[] ExclusiveZones = { "L Lado", "L Frente", "Letreiro Arriegua", "Letreiro" };

    private readonly IReservationRepository _reservationRepository;
    private readonly ITableRepository _tableRepository;
    private readonly IAuditService _auditService;

    public ReservationService(
        IReservationRepository reservationRepository,
        ITableRepository tableRepository,
        IAuditService auditService)
    {
        _reservationRepository = reservationRepository;
        _tableRepository = tableRepository;
        _auditService = auditService;
    }

    public async Task<IReadOnlyList<ReservationResponse>> GetReservationsAsync(
        ReservationFilter filter,
        CancellationToken cancellationToken = default)
    {
        var targetDate = ParseDateOrDefault(filter.Date, DateOnly.FromDateTime(DateTime.Today));

        var reservations = await _reservationRepository.GetByDateAsync(
            targetDate,
            filter.Status,
            filter.Zone,
            filter.TableId,
            filter.Search,
            cancellationToken);

        return reservations.Select(MapToResponse).ToList();
    }

    public async Task<DayReservationsSummaryResponse> GetSummaryAsync(
        string? dateStr,
        CancellationToken cancellationToken = default)
    {
        var targetDate = ParseDateOrDefault(dateStr, DateOnly.FromDateTime(DateTime.Today));

        var reservations = await _reservationRepository.GetByDateAsync(
            targetDate,
            null,
            null,
            null,
            null,
            cancellationToken);

        var tables = await _tableRepository.GetAllAsync(activeOnly: true, cancellationToken);

        var activeReservations = reservations
            .Where(r => r.Status != ReservationStatuses.Cancelled && r.Status != ReservationStatuses.NoShow)
            .ToList();

        var confirmedCount = reservations.Count(r => r.Status == ReservationStatuses.Confirmed);
        var seatedCount = reservations.Count(r => r.Status == ReservationStatuses.Seated);
        var pendingCount = reservations.Count(r => r.Status == ReservationStatuses.Pending);
        var completedCount = reservations.Count(r => r.Status == ReservationStatuses.Completed);
        var cancelledCount = reservations.Count(r => r.Status == ReservationStatuses.Cancelled || r.Status == ReservationStatuses.NoShow);
        var totalGuests = activeReservations.Sum(r => r.PartySize);

        var occupiedTableIds = activeReservations
            .Where(r => r.RestaurantTableId.HasValue)
            .Select(r => r.RestaurantTableId!.Value)
            .ToHashSet();

        var zonesList = new List<ZoneAvailabilityResponse>();
        var zoneNames = new[] { "Salão", "L Lado", "L Frente", "Letreiro Arriegua" };

        foreach (var zoneName in zoneNames)
        {
            var isExclusive = IsZoneExclusive(zoneName);
            var zoneTables = tables.Where(t => string.Equals(t.Zone, zoneName, StringComparison.OrdinalIgnoreCase)).ToList();
            var zoneReservations = activeReservations
                .Where(r => string.Equals(r.Zone, zoneName, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var exclusiveRes = isExclusive ? zoneReservations.FirstOrDefault() : null;

            var status = "Available";
            if (isExclusive)
            {
                if (exclusiveRes != null)
                {
                    status = exclusiveRes.Status == ReservationStatuses.Seated ? "Seated" : "Reserved";
                }
            }
            else
            {
                var reservedCount = zoneTables.Count(t => occupiedTableIds.Contains(t.Id));
                if (reservedCount >= zoneTables.Count && zoneTables.Count > 0)
                {
                    status = "Reserved";
                }
            }

            zonesList.Add(new ZoneAvailabilityResponse
            {
                Zone = zoneName,
                IsExclusiveZone = isExclusive,
                Status = status,
                TotalTablesCount = zoneTables.Count,
                AvailableTablesCount = isExclusive
                    ? (exclusiveRes == null ? zoneTables.Count : 0)
                    : zoneTables.Count(t => !occupiedTableIds.Contains(t.Id)),
                ReservedTablesCount = isExclusive
                    ? (exclusiveRes == null ? 0 : zoneTables.Count)
                    : zoneTables.Count(t => occupiedTableIds.Contains(t.Id)),
                ExclusiveReservationId = exclusiveRes?.Id,
                ExclusiveCustomerName = exclusiveRes?.CustomerName,
                ExclusiveCustomerPhone = exclusiveRes?.CustomerPhone,
                ExclusiveReservationTime = exclusiveRes != null ? FormatTime(exclusiveRes.ReservationTime) : null,
                ExclusivePartySize = exclusiveRes?.PartySize
            });
        }

        var availableTablesCount = tables.Count(t => !occupiedTableIds.Contains(t.Id));

        return new DayReservationsSummaryResponse
        {
            Date = targetDate.ToString("yyyy-MM-dd"),
            TotalReservations = reservations.Count,
            ConfirmedCount = confirmedCount,
            SeatedCount = seatedCount,
            PendingCount = pendingCount,
            CompletedCount = completedCount,
            CancelledCount = cancelledCount,
            TotalGuestsExpected = totalGuests,
            AvailableTablesCount = availableTablesCount,
            Zones = zonesList
        };
    }

    public async Task<ReservationResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var reservation = await _reservationRepository.GetByIdWithTableAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Reserva", id);

        return MapToResponse(reservation);
    }

    public async Task<IReadOnlyList<RestaurantTableResponse>> GetTablesAsync(
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var tables = await _tableRepository.GetAllAsync(activeOnly, cancellationToken);
        return tables.OrderBy(t => t.TableNumber).Select(MapTableToResponse).ToList();
    }

    public async Task<IReadOnlyList<TableAvailabilityResponse>> GetTablesAvailabilityAsync(
        string? dateStr,
        string? timeStr,
        CancellationToken cancellationToken = default)
    {
        var targetDate = ParseDateOrDefault(dateStr, DateOnly.FromDateTime(DateTime.Today));
        var targetTime = ParseTimeOrDefault(timeStr, DateTime.Now.TimeOfDay);

        var tables = await _tableRepository.GetAllAsync(activeOnly: true, cancellationToken);

        var dayReservations = await _reservationRepository.GetByDateAsync(
            targetDate,
            null,
            null,
            null,
            null,
            cancellationToken);

        var activeReservations = dayReservations
            .Where(r => r.Status != ReservationStatuses.Cancelled && r.Status != ReservationStatuses.NoShow)
            .ToList();

        var result = new List<TableAvailabilityResponse>();

        foreach (var table in tables.OrderBy(t => t.TableNumber))
        {
            var isExclusive = IsZoneExclusive(table.Zone);

            // Check if there is an active reservation overlapping this table or this exclusive zone
            TableReservation? matchingReservation = null;

            if (isExclusive)
            {
                matchingReservation = activeReservations.FirstOrDefault(r =>
                    string.Equals(r.Zone, table.Zone, StringComparison.OrdinalIgnoreCase) &&
                    IsTimeOverlap(r.ReservationTime, targetTime, DefaultReservationDuration));
            }
            else
            {
                matchingReservation = activeReservations.FirstOrDefault(r =>
                    r.RestaurantTableId == table.Id &&
                    IsTimeOverlap(r.ReservationTime, targetTime, DefaultReservationDuration));
            }

            var status = "Available";
            if (matchingReservation != null)
            {
                status = matchingReservation.Status == ReservationStatuses.Seated ? "Seated" : "Reserved";
            }

            result.Add(new TableAvailabilityResponse
            {
                TableId = table.Id,
                TableNumber = table.TableNumber,
                Code = table.Code,
                Label = table.Label,
                Zone = table.Zone,
                IsExclusiveZone = isExclusive,
                Capacity = table.Capacity,
                PositionX = table.PositionX,
                PositionY = table.PositionY,
                Shape = table.Shape,
                IsActive = table.IsActive,
                Status = status,
                ActiveReservationId = matchingReservation?.Id,
                ReservedCustomerName = matchingReservation?.CustomerName,
                ReservedCustomerPhone = matchingReservation?.CustomerPhone,
                ReservationTime = matchingReservation != null ? FormatTime(matchingReservation.ReservationTime) : null,
                ReservedPartySize = matchingReservation?.PartySize,
                SpecialRequests = matchingReservation?.SpecialRequests
            });
        }

        return result;
    }

    public async Task<ReservationResponse> CreateAsync(
        CreateReservationRequest request,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var targetDate = ParseDateOrDefault(request.ReservationDate, DateOnly.FromDateTime(DateTime.Today));
        var targetTime = ParseTimeOrDefault(request.ReservationTime, TimeSpan.FromHours(19));
        var zone = string.IsNullOrWhiteSpace(request.Zone) ? "Salão" : request.Zone.Trim();
        var isExclusive = IsZoneExclusive(zone);

        RestaurantTable? table = null;
        if (request.RestaurantTableId.HasValue)
        {
            table = await _tableRepository.GetByIdAsync(request.RestaurantTableId.Value, cancellationToken)
                ?? throw new EntityNotFoundException("Mesa", request.RestaurantTableId.Value);

            zone = table.Zone;
            isExclusive = IsZoneExclusive(zone);
        }

        // Check conflicts
        if (isExclusive)
        {
            var conflict = await _reservationRepository.GetActiveConflictForExclusiveZoneAsync(
                zone,
                targetDate,
                targetTime,
                DefaultReservationDuration,
                null,
                cancellationToken);

            if (conflict != null)
            {
                await _auditService.LogAsync(
                    AuditActions.ReservationConflict,
                    isSuccess: false,
                    userId: userId,
                    details: $"Conflito ao tentar reservar a área exclusiva '{zone}' para {request.CustomerName} no dia {targetDate:yyyy-MM-dd} às {FormatTime(targetTime)}. Conflito com reserva {conflict.Id} ({conflict.CustomerName}).",
                    cancellationToken: cancellationToken);

                throw new BusinessValidationException(
                    $"A área '{zone}' já possui uma reserva ativa para {conflict.CustomerName} às {FormatTime(conflict.ReservationTime)} no dia {targetDate:dd/MM/yyyy}. As áreas laterais aceitam no máximo 1 reserva por horário.");
            }
        }
        else if (table != null)
        {
            var conflict = await _reservationRepository.GetActiveConflictForTableAsync(
                table.Id,
                targetDate,
                targetTime,
                DefaultReservationDuration,
                null,
                cancellationToken);

            if (conflict != null)
            {
                await _auditService.LogAsync(
                    AuditActions.ReservationConflict,
                    isSuccess: false,
                    userId: userId,
                    details: $"Conflito na mesa {table.Label} para {request.CustomerName} às {FormatTime(targetTime)}. Conflito com reserva {conflict.Id}.",
                    cancellationToken: cancellationToken);

                throw new BusinessValidationException(
                    $"A mesa {table.Label} já possui uma reserva ativa para {conflict.CustomerName} às {FormatTime(conflict.ReservationTime)} no dia {targetDate:dd/MM/yyyy}.");
            }
        }

        var status = string.IsNullOrWhiteSpace(request.Status) ? ReservationStatuses.Confirmed : request.Status;

        var reservation = new TableReservation(
            customerName: request.CustomerName,
            customerPhone: request.CustomerPhone,
            reservationDate: targetDate,
            reservationTime: targetTime,
            partySize: request.PartySize,
            zone: zone,
            restaurantTableId: table?.Id,
            specialRequests: request.SpecialRequests,
            status: status,
            createdByUserId: userId);

        await _reservationRepository.AddAsync(reservation, cancellationToken);

        await _auditService.LogAsync(
            AuditActions.ReservationCreated,
            isSuccess: true,
            userId: userId,
            entityType: "TableReservation",
            entityId: reservation.Id.ToString(),
            details: $"Reserva criada para {reservation.CustomerName} ({reservation.PartySize} pessoas) na zona '{reservation.Zone}' (Mesa: {table?.Label ?? "N/A"}) no dia {reservation.ReservationDate:yyyy-MM-dd} às {FormatTime(reservation.ReservationTime)}.",
            cancellationToken: cancellationToken);

        var created = await _reservationRepository.GetByIdWithTableAsync(reservation.Id, cancellationToken);
        return MapToResponse(created ?? reservation);
    }

    public async Task<ReservationResponse> UpdateAsync(
        Guid id,
        UpdateReservationRequest request,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var reservation = await _reservationRepository.GetByIdWithTableAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Reserva", id);

        var targetDate = ParseDateOrDefault(request.ReservationDate, reservation.ReservationDate);
        var targetTime = ParseTimeOrDefault(request.ReservationTime, reservation.ReservationTime);
        var zone = string.IsNullOrWhiteSpace(request.Zone) ? reservation.Zone : request.Zone.Trim();
        var isExclusive = IsZoneExclusive(zone);

        RestaurantTable? table = null;
        if (request.RestaurantTableId.HasValue)
        {
            table = await _tableRepository.GetByIdAsync(request.RestaurantTableId.Value, cancellationToken)
                ?? throw new EntityNotFoundException("Mesa", request.RestaurantTableId.Value);

            zone = table.Zone;
            isExclusive = IsZoneExclusive(zone);
        }

        // Check conflicts excluding current reservation
        if (isExclusive)
        {
            var conflict = await _reservationRepository.GetActiveConflictForExclusiveZoneAsync(
                zone,
                targetDate,
                targetTime,
                DefaultReservationDuration,
                reservation.Id,
                cancellationToken);

            if (conflict != null)
            {
                throw new BusinessValidationException(
                    $"A área '{zone}' já possui uma reserva ativa para {conflict.CustomerName} às {FormatTime(conflict.ReservationTime)} no dia {targetDate:dd/MM/yyyy}.");
            }
        }
        else if (table != null)
        {
            var conflict = await _reservationRepository.GetActiveConflictForTableAsync(
                table.Id,
                targetDate,
                targetTime,
                DefaultReservationDuration,
                reservation.Id,
                cancellationToken);

            if (conflict != null)
            {
                throw new BusinessValidationException(
                    $"A mesa {table.Label} já possui uma reserva ativa para {conflict.CustomerName} às {FormatTime(conflict.ReservationTime)} no dia {targetDate:dd/MM/yyyy}.");
            }
        }

        reservation.Update(
            customerName: request.CustomerName,
            customerPhone: request.CustomerPhone,
            reservationDate: targetDate,
            reservationTime: targetTime,
            partySize: request.PartySize,
            zone: zone,
            restaurantTableId: table?.Id,
            specialRequests: request.SpecialRequests,
            status: request.Status);

        await _reservationRepository.UpdateAsync(reservation, cancellationToken);

        await _auditService.LogAsync(
            AuditActions.ReservationUpdated,
            isSuccess: true,
            userId: userId,
            entityType: "TableReservation",
            entityId: reservation.Id.ToString(),
            details: $"Reserva atualizada para {reservation.CustomerName} na zona '{reservation.Zone}' (Mesa: {table?.Label ?? "N/A"}).",
            cancellationToken: cancellationToken);

        var updated = await _reservationRepository.GetByIdWithTableAsync(reservation.Id, cancellationToken);
        return MapToResponse(updated ?? reservation);
    }

    public async Task<ReservationResponse> UpdateStatusAsync(
        Guid id,
        UpdateReservationStatusRequest request,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var reservation = await _reservationRepository.GetByIdWithTableAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Reserva", id);

        var normalizedStatus = request.Status?.Trim();

        if (string.Equals(normalizedStatus, ReservationStatuses.Cancelled, StringComparison.OrdinalIgnoreCase))
        {
            reservation.Cancel(request.Reason);
        }
        else if (string.Equals(normalizedStatus, ReservationStatuses.Confirmed, StringComparison.OrdinalIgnoreCase))
        {
            reservation.Confirm();
        }
        else if (string.Equals(normalizedStatus, ReservationStatuses.Seated, StringComparison.OrdinalIgnoreCase))
        {
            reservation.Seat();
        }
        else if (string.Equals(normalizedStatus, ReservationStatuses.Completed, StringComparison.OrdinalIgnoreCase))
        {
            reservation.Complete();
        }
        else if (string.Equals(normalizedStatus, ReservationStatuses.NoShow, StringComparison.OrdinalIgnoreCase))
        {
            reservation.MarkNoShow();
        }
        else
        {
            throw new BusinessValidationException($"Status '{request.Status}' inválido.");
        }

        await _reservationRepository.UpdateAsync(reservation, cancellationToken);

        await _auditService.LogAsync(
            AuditActions.ReservationStatusChanged,
            isSuccess: true,
            userId: userId,
            entityType: "TableReservation",
            entityId: reservation.Id.ToString(),
            details: $"Status da reserva de {reservation.CustomerName} alterado para {reservation.Status}.",
            cancellationToken: cancellationToken);

        return MapToResponse(reservation);
    }

    public async Task DeleteAsync(
        Guid id,
        Guid? userId = null,
        CancellationToken cancellationToken = default)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new EntityNotFoundException("Reserva", id);

        await _reservationRepository.DeleteAsync(reservation, cancellationToken);

        await _auditService.LogAsync(
            AuditActions.ReservationCancelled,
            isSuccess: true,
            userId: userId,
            entityType: "TableReservation",
            entityId: reservation.Id.ToString(),
            details: $"Reserva de {reservation.CustomerName} excluída/cancelada.",
            cancellationToken: cancellationToken);
    }

    // ─── Helpers ────────────────────────────────────────────────────────────────

    private static bool IsZoneExclusive(string zone)
    {
        return ExclusiveZones.Any(z => string.Equals(z, zone, StringComparison.OrdinalIgnoreCase));
    }

    private static bool IsTimeOverlap(TimeSpan t1, TimeSpan t2, TimeSpan duration)
    {
        var diff = (t1 - t2).Duration();
        return diff < duration;
    }

    private static DateOnly ParseDateOrDefault(string? dateStr, DateOnly fallback)
    {
        if (string.IsNullOrWhiteSpace(dateStr)) return fallback;
        return DateOnly.TryParse(dateStr, CultureInfo.InvariantCulture, out var d) ? d : fallback;
    }

    private static TimeSpan ParseTimeOrDefault(string? timeStr, TimeSpan fallback)
    {
        if (string.IsNullOrWhiteSpace(timeStr)) return fallback;
        if (TimeSpan.TryParse(timeStr, CultureInfo.InvariantCulture, out var t)) return t;
        if (DateTime.TryParseExact(timeStr, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return dt.TimeOfDay;
        return fallback;
    }

    private static string FormatTime(TimeSpan time)
    {
        return $"{time.Hours:D2}:{time.Minutes:D2}";
    }

    private static ReservationResponse MapToResponse(TableReservation r)
    {
        return new ReservationResponse
        {
            Id = r.Id,
            CustomerName = r.CustomerName,
            CustomerPhone = r.CustomerPhone,
            ReservationDate = r.ReservationDate.ToString("yyyy-MM-dd"),
            ReservationTime = FormatTime(r.ReservationTime),
            PartySize = r.PartySize,
            Zone = r.Zone,
            RestaurantTableId = r.RestaurantTableId,
            TableNumber = r.RestaurantTable?.TableNumber,
            TableCode = r.RestaurantTable?.Code,
            TableLabel = r.RestaurantTable?.Label,
            Status = r.Status,
            SpecialRequests = r.SpecialRequests,
            CreatedByUserId = r.CreatedByUserId,
            CreatedAt = r.CreatedAt,
            UpdatedAt = r.UpdatedAt
        };
    }

    private static RestaurantTableResponse MapTableToResponse(RestaurantTable t)
    {
        return new RestaurantTableResponse
        {
            Id = t.Id,
            TableNumber = t.TableNumber,
            Code = t.Code,
            Label = t.Label,
            Zone = t.Zone,
            IsExclusiveZone = t.IsExclusiveZone,
            Capacity = t.Capacity,
            PositionX = t.PositionX,
            PositionY = t.PositionY,
            Shape = t.Shape,
            IsActive = t.IsActive
        };
    }
}
