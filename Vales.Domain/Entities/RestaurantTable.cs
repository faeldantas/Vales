using Vales.Domain.Exceptions;

namespace Vales.Domain.Entities;

public class RestaurantTable
{
    public Guid Id { get; private set; }
    public int TableNumber { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Label { get; private set; } = string.Empty;
    public string Zone { get; private set; } = string.Empty;
    public bool IsExclusiveZone { get; private set; }
    public int Capacity { get; private set; }
    public double PositionX { get; private set; }
    public double PositionY { get; private set; }
    public string Shape { get; private set; } = "square";
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Navigation
    public ICollection<TableReservation> Reservations { get; private set; } = new List<TableReservation>();

    // For EF Core
    protected RestaurantTable()
    {
    }

    public RestaurantTable(
        int tableNumber,
        string code,
        string label,
        string zone,
        bool isExclusiveZone = false,
        int capacity = 4,
        double positionX = 0,
        double positionY = 0,
        string shape = "square")
    {
        if (tableNumber <= 0)
            throw new BusinessValidationException("O número da mesa deve ser maior que zero.");

        if (string.IsNullOrWhiteSpace(code))
            throw new BusinessValidationException("O código da mesa é obrigatório.");

        if (string.IsNullOrWhiteSpace(label))
            throw new BusinessValidationException("O nome/rótulo da mesa é obrigatório.");

        if (string.IsNullOrWhiteSpace(zone))
            throw new BusinessValidationException("A zona da mesa é obrigatória.");

        Id = Guid.NewGuid();
        TableNumber = tableNumber;
        Code = code.Trim().ToUpperInvariant();
        Label = label.Trim();
        Zone = zone.Trim();
        IsExclusiveZone = isExclusiveZone;
        Capacity = capacity > 0 ? capacity : 4;
        PositionX = positionX;
        PositionY = positionY;
        Shape = string.IsNullOrWhiteSpace(shape) ? "square" : shape.Trim().ToLowerInvariant();
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string label,
        string zone,
        bool isExclusiveZone,
        int capacity,
        double positionX,
        double positionY,
        string shape)
    {
        if (string.IsNullOrWhiteSpace(label))
            throw new BusinessValidationException("O nome/rótulo da mesa é obrigatório.");

        if (string.IsNullOrWhiteSpace(zone))
            throw new BusinessValidationException("A zona da mesa é obrigatória.");

        Label = label.Trim();
        Zone = zone.Trim();
        IsExclusiveZone = isExclusiveZone;
        Capacity = capacity > 0 ? capacity : 4;
        PositionX = positionX;
        PositionY = positionY;
        Shape = string.IsNullOrWhiteSpace(shape) ? "square" : shape.Trim().ToLowerInvariant();
    }

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
