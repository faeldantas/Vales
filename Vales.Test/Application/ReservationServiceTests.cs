using Moq;
using Vales.Application.DTOs.Reservation;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Interfaces.Services;
using Vales.Application.Services;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Application;

public class ReservationServiceTests
{
    private readonly Mock<IReservationRepository> _reservationRepoMock;
    private readonly Mock<ITableRepository> _tableRepoMock;
    private readonly Mock<IAuditService> _auditServiceMock;
    private readonly ReservationService _reservationService;

    public ReservationServiceTests()
    {
        _reservationRepoMock = new Mock<IReservationRepository>();
        _tableRepoMock = new Mock<ITableRepository>();
        _auditServiceMock = new Mock<IAuditService>();

        _reservationService = new ReservationService(
            _reservationRepoMock.Object,
            _tableRepoMock.Object,
            _auditServiceMock.Object);
    }

    [Fact]
    public async Task Should_Create_Reservation_Successfully()
    {
        // Arrange
        var request = new CreateReservationRequest
        {
            CustomerName = "Beatriz Silva",
            CustomerPhone = "(88) 99123-4567",
            ReservationDate = "2026-08-20",
            ReservationTime = "19:30",
            PartySize = 4,
            Zone = "Salão"
        };

        _reservationRepoMock.Setup(r => r.GetByIdWithTableAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid id, CancellationToken _) => new TableReservation(
                request.CustomerName,
                request.CustomerPhone,
                DateOnly.Parse("2026-08-20"),
                TimeSpan.Parse("19:30"),
                request.PartySize,
                request.Zone));

        // Act
        var result = await _reservationService.CreateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Beatriz Silva", result.CustomerName);
        Assert.Equal("19:30", result.ReservationTime);
        _reservationRepoMock.Verify(r => r.AddAsync(It.IsAny<TableReservation>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Block_Duplicate_Booking_On_Exclusive_Zone()
    {
        // Arrange - L Lado already has an active reservation
        var date = DateOnly.Parse("2026-08-20");
        var time = TimeSpan.Parse("19:30");

        var existingConflict = new TableReservation(
            "Cliente Existente",
            "88999990000",
            date,
            time,
            8,
            "L Lado");

        _reservationRepoMock.Setup(r => r.GetActiveConflictForExclusiveZoneAsync(
                "L Lado",
                date,
                time,
                It.IsAny<TimeSpan>(),
                null,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingConflict);

        var request = new CreateReservationRequest
        {
            CustomerName = "Novo Cliente",
            CustomerPhone = "88998887777",
            ReservationDate = "2026-08-20",
            ReservationTime = "19:30",
            PartySize = 10,
            Zone = "L Lado"
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BusinessValidationException>(() =>
            _reservationService.CreateAsync(request));

        Assert.Contains("já possui uma reserva ativa", ex.Message);
    }

    [Fact]
    public async Task Should_Update_Reservation_Status_To_Cancelled()
    {
        // Arrange
        var res = new TableReservation(
            "Cliente Teste",
            "88999991111",
            DateOnly.FromDateTime(DateTime.Today),
            new TimeSpan(20, 0, 0),
            4,
            "Salão");

        _reservationRepoMock.Setup(r => r.GetByIdWithTableAsync(res.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(res);

        var statusRequest = new UpdateReservationStatusRequest
        {
            Status = "Cancelled",
            Reason = "Imprevisto pessoal"
        };

        // Act
        var result = await _reservationService.UpdateStatusAsync(res.Id, statusRequest);

        // Assert
        Assert.Equal(ReservationStatuses.Cancelled, result.Status);
        _reservationRepoMock.Verify(r => r.UpdateAsync(It.IsAny<TableReservation>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
