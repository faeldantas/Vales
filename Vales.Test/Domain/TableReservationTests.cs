using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Domain;

public class TableReservationTests
{
    [Fact]
    public void Should_Create_Reservation_With_Valid_Data()
    {
        // Arrange
        var today = DateOnly.FromDateTime(DateTime.Today);
        var time = new TimeSpan(19, 30, 0);

        // Act
        var res = new TableReservation(
            "Carlos Eduardo",
            "(88) 99999-8888",
            today,
            time,
            6,
            "Salão",
            null,
            "Mesa próxima à janela",
            ReservationStatuses.Confirmed);

        // Assert
        Assert.NotEqual(Guid.Empty, res.Id);
        Assert.Equal("Carlos Eduardo", res.CustomerName);
        Assert.Equal("(88) 99999-8888", res.CustomerPhone);
        Assert.Equal(today, res.ReservationDate);
        Assert.Equal(time, res.ReservationTime);
        Assert.Equal(6, res.PartySize);
        Assert.Equal("Salão", res.Zone);
        Assert.Equal(ReservationStatuses.Confirmed, res.Status);
    }

    [Theory]
    [InlineData("", "88999998888", "Salão", 2)]
    [InlineData("Carlos", "", "Salão", 2)]
    [InlineData("Carlos", "88999998888", "", 2)]
    [InlineData("Carlos", "88999998888", "Salão", 0)]
    [InlineData("Carlos", "88999998888", "Salão", -2)]
    public void Should_Throw_Exception_When_Required_Fields_Are_Invalid(
        string name, string phone, string zone, int partySize)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var time = new TimeSpan(19, 0, 0);

        Assert.Throws<BusinessValidationException>(() =>
            new TableReservation(name, phone, today, time, partySize, zone));
    }

    [Fact]
    public void Should_Transition_Status_Correctly()
    {
        // Arrange
        var res = new TableReservation("João", "88999991111", DateOnly.FromDateTime(DateTime.Today), new TimeSpan(19, 0, 0), 2, "Salão");

        // Act & Assert
        res.Seat();
        Assert.Equal(ReservationStatuses.Seated, res.Status);

        res.Complete();
        Assert.Equal(ReservationStatuses.Completed, res.Status);

        res.Cancel("Cliente desmarcou");
        Assert.Equal(ReservationStatuses.Cancelled, res.Status);
        Assert.Contains("Cliente desmarcou", res.SpecialRequests);
    }
}
