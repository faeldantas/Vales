using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Domain;

public class MonthlyClosingTests
{
    [Fact]
    public void Should_Create_Monthly_Closing_And_Accumulate_Items()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var closing = new MonthlyClosing(2026, 8, userId, "Fechamento Agosto/2026");

        var emp1 = Guid.NewGuid();
        var emp2 = Guid.NewGuid();

        // Act
        closing.AddItem(emp1, "João", "Atendente", 270.00m, 4);
        closing.AddItem(emp2, "Maria", "Cozinheira", 150.00m, 2);

        // Assert
        Assert.NotEqual(Guid.Empty, closing.Id);
        Assert.Equal(2026, closing.Year);
        Assert.Equal(8, closing.Month);
        Assert.Equal(userId, closing.ClosedByUserId);
        Assert.Equal(2, closing.TotalEmployeesCount);
        Assert.Equal(420.00m, closing.TotalAmountDeducted);
        Assert.Equal(2, closing.Items.Count);
    }

    [Theory]
    [InlineData(1999, 5)]
    [InlineData(2026, 0)]
    [InlineData(2026, 13)]
    public void Should_Throw_Exception_When_Year_Or_Month_Are_Invalid(int year, int month)
    {
        // Act & Assert
        Assert.Throws<BusinessValidationException>(() => new MonthlyClosing(year, month, Guid.NewGuid()));
    }
}
