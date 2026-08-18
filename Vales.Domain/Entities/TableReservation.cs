using Vales.Domain.Exceptions;

namespace Vales.Domain.Entities;

public static class ReservationStatuses
{
    public const string Pending = "Pending";
    public const string Confirmed = "Confirmed";
    public const string Seated = "Seated";
    public const string Completed = "Completed";
    public const string Cancelled = "Cancelled";
    public const string NoShow = "NoShow";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Pending,
        Confirmed,
        Seated,
        Completed,
        Cancelled,
        NoShow
    };
}

public class TableReservation
{
    public Guid Id { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerPhone { get; private set; } = string.Empty;
    public DateOnly ReservationDate { get; private set; }
    public TimeSpan ReservationTime { get; private set; }
    public int PartySize { get; private set; }
    public string Zone { get; private set; } = string.Empty;
    public Guid? RestaurantTableId { get; private set; }
    public RestaurantTable? RestaurantTable { get; private set; }
    public string Status { get; private set; } = ReservationStatuses.Pending;
    public string? SpecialRequests { get; private set; }
    public Guid? CreatedByUserId { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // For EF Core
    protected TableReservation()
    {
    }

    public TableReservation(
        string customerName,
        string customerPhone,
        DateOnly reservationDate,
        TimeSpan reservationTime,
        int partySize,
        string zone,
        Guid? restaurantTableId = null,
        string? specialRequests = null,
        string status = ReservationStatuses.Confirmed,
        Guid? createdByUserId = null)
    {
        Validate(customerName, customerPhone, partySize, zone);

        Id = Guid.NewGuid();
        CustomerName = customerName.Trim();
        CustomerPhone = customerPhone.Trim();
        ReservationDate = reservationDate;
        ReservationTime = reservationTime;
        PartySize = partySize > 0 ? partySize : 1;
        Zone = zone.Trim();
        RestaurantTableId = restaurantTableId;
        SpecialRequests = string.IsNullOrWhiteSpace(specialRequests) ? null : specialRequests.Trim();
        Status = NormalizeStatus(status);
        CreatedByUserId = createdByUserId;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(
        string customerName,
        string customerPhone,
        DateOnly reservationDate,
        TimeSpan reservationTime,
        int partySize,
        string zone,
        Guid? restaurantTableId,
        string? specialRequests,
        string? status = null)
    {
        Validate(customerName, customerPhone, partySize, zone);

        CustomerName = customerName.Trim();
        CustomerPhone = customerPhone.Trim();
        ReservationDate = reservationDate;
        ReservationTime = reservationTime;
        PartySize = partySize > 0 ? partySize : 1;
        Zone = zone.Trim();
        RestaurantTableId = restaurantTableId;
        SpecialRequests = string.IsNullOrWhiteSpace(specialRequests) ? null : specialRequests.Trim();

        if (!string.IsNullOrWhiteSpace(status))
        {
            Status = NormalizeStatus(status);
        }

        UpdatedAt = DateTime.UtcNow;
    }

    public void Confirm()
    {
        Status = ReservationStatuses.Confirmed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Seat()
    {
        Status = ReservationStatuses.Seated;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Complete()
    {
        Status = ReservationStatuses.Completed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel(string? reason = null)
    {
        Status = ReservationStatuses.Cancelled;
        if (!string.IsNullOrWhiteSpace(reason))
        {
            SpecialRequests = string.IsNullOrWhiteSpace(SpecialRequests)
                ? $"[Cancelado]: {reason.Trim()}"
                : $"{SpecialRequests} | [Cancelado]: {reason.Trim()}";
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkNoShow()
    {
        Status = ReservationStatuses.NoShow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AssignTable(Guid tableId, string tableZone)
    {
        RestaurantTableId = tableId;
        Zone = tableZone;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UnassignTable()
    {
        RestaurantTableId = null;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void Validate(string customerName, string customerPhone, int partySize, string zone)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new BusinessValidationException("O nome do cliente é obrigatório para a reserva.");

        if (string.IsNullOrWhiteSpace(customerPhone))
            throw new BusinessValidationException("O telefone/WhatsApp do cliente é obrigatório para a reserva.");

        if (partySize <= 0)
            throw new BusinessValidationException("A quantidade de pessoas deve ser no mínimo 1.");

        if (string.IsNullOrWhiteSpace(zone))
            throw new BusinessValidationException("A zona da reserva é obrigatória.");
    }

    private static string NormalizeStatus(string status)
    {
        var match = ReservationStatuses.All.FirstOrDefault(s =>
            string.Equals(s, status, StringComparison.OrdinalIgnoreCase));

        return match ?? ReservationStatuses.Pending;
    }
}
