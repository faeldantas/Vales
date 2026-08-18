namespace Vales.Application.DTOs.Reservation;

public class RestaurantTableResponse
{
    public Guid Id { get; set; }
    public int TableNumber { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public bool IsExclusiveZone { get; set; }
    public int Capacity { get; set; }
    public double PositionX { get; set; }
    public double PositionY { get; set; }
    public string Shape { get; set; } = "square";
    public bool IsActive { get; set; }
}

public class ReservationResponse
{
    public Guid Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string ReservationDate { get; set; } = string.Empty; // "yyyy-MM-dd"
    public string ReservationTime { get; set; } = string.Empty; // "HH:mm"
    public int PartySize { get; set; }
    public string Zone { get; set; } = string.Empty;
    public Guid? RestaurantTableId { get; set; }
    public int? TableNumber { get; set; }
    public string? TableCode { get; set; }
    public string? TableLabel { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? SpecialRequests { get; set; }
    public Guid? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateReservationRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string ReservationDate { get; set; } = string.Empty; // "yyyy-MM-dd"
    public string ReservationTime { get; set; } = string.Empty; // "HH:mm"
    public int PartySize { get; set; } = 2;
    public string Zone { get; set; } = "Salão";
    public Guid? RestaurantTableId { get; set; }
    public string? SpecialRequests { get; set; }
    public string Status { get; set; } = "Confirmed";
}

public class UpdateReservationRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string ReservationDate { get; set; } = string.Empty;
    public string ReservationTime { get; set; } = string.Empty;
    public int PartySize { get; set; } = 2;
    public string Zone { get; set; } = "Salão";
    public Guid? RestaurantTableId { get; set; }
    public string? SpecialRequests { get; set; }
    public string? Status { get; set; }
}

public class UpdateReservationStatusRequest
{
    public string Status { get; set; } = string.Empty;
    public string? Reason { get; set; }
}

public class TableAvailabilityResponse
{
    public Guid TableId { get; set; }
    public int TableNumber { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public bool IsExclusiveZone { get; set; }
    public int Capacity { get; set; }
    public double PositionX { get; set; }
    public double PositionY { get; set; }
    public string Shape { get; set; } = "square";
    public bool IsActive { get; set; }

    // Live availability status for current view date & time
    public string Status { get; set; } = "Available"; // "Available", "Reserved", "Seated", "Unavailable"
    public Guid? ActiveReservationId { get; set; }
    public string? ReservedCustomerName { get; set; }
    public string? ReservedCustomerPhone { get; set; }
    public string? ReservationTime { get; set; }
    public int? ReservedPartySize { get; set; }
    public string? SpecialRequests { get; set; }
}

public class ZoneAvailabilityResponse
{
    public string Zone { get; set; } = string.Empty;
    public bool IsExclusiveZone { get; set; }
    public string Status { get; set; } = "Available"; // "Available", "Reserved", "Seated"
    public int TotalTablesCount { get; set; }
    public int AvailableTablesCount { get; set; }
    public int ReservedTablesCount { get; set; }
    public Guid? ExclusiveReservationId { get; set; }
    public string? ExclusiveCustomerName { get; set; }
    public string? ExclusiveCustomerPhone { get; set; }
    public string? ExclusiveReservationTime { get; set; }
    public int? ExclusivePartySize { get; set; }
}

public class DayReservationsSummaryResponse
{
    public string Date { get; set; } = string.Empty;
    public int TotalReservations { get; set; }
    public int ConfirmedCount { get; set; }
    public int SeatedCount { get; set; }
    public int PendingCount { get; set; }
    public int CompletedCount { get; set; }
    public int CancelledCount { get; set; }
    public int TotalGuestsExpected { get; set; }
    public int AvailableTablesCount { get; set; }
    public IReadOnlyList<ZoneAvailabilityResponse> Zones { get; set; } = new List<ZoneAvailabilityResponse>();
}

public class ReservationFilter
{
    public string? Date { get; set; } // "yyyy-MM-dd"
    public string? Status { get; set; }
    public string? Zone { get; set; }
    public Guid? TableId { get; set; }
    public string? Search { get; set; }
}
