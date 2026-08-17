using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Domain;

public class MonthlyClosingTests
{
    [Fact]
    public void Should_Create_Monthly_Closing_And_Accumulate_Items_With_Fortnight_And_Final_Payments()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var closing = new MonthlyClosing(2026, 8, userId, "Fechamento Agosto/2026");

        var emp1 = Guid.NewGuid();
        var emp2 = Guid.NewGuid();

        // Act: João receives 810 on day 20, had 270 in vouchers -> receives 540 on day 05
        closing.AddItem(emp1, "João", "Atendente", "88999999999", 1620.00m, 810.00m, 270.00m, 4);

        // Maria receives 810 on day 20, had 150 in vouchers -> receives 660 on day 05
        closing.AddItem(emp2, "Maria", "Cozinheira", "88988888888", 1620.00m, 810.00m, 150.00m, 2);

        // Assert
        Assert.NotEqual(Guid.Empty, closing.Id);
        Assert.Equal(2026, closing.Year);
        Assert.Equal(8, closing.Month);
        Assert.Equal(userId, closing.ClosedByUserId);
        Assert.Equal(2, closing.TotalEmployeesCount);
        Assert.Equal(3240.00m, closing.TotalBaseSalary);
        Assert.Equal(420.00m, closing.TotalAmountDeducted); // 270 + 150
        Assert.Equal(1620.00m, closing.TotalAdvanceAmount); // 810 + 810
        Assert.Equal(1200.00m, closing.TotalFinalPaymentAmount); // 540 + 660 = 1200
        Assert.Equal(2820.00m, closing.TotalNetPayroll); // 1620 + 1200
        Assert.Equal(2, closing.Items.Count);

        var firstItem = closing.Items.First(i => i.EmployeeId == emp1);
        Assert.Equal(1620.00m, firstItem.BaseSalary);
        Assert.Equal(810.00m, firstItem.AdvanceAmount);
        Assert.Equal(270.00m, firstItem.TotalAmount);
        Assert.Equal(540.00m, firstItem.FinalPaymentAmount);
        Assert.Equal(1350.00m, firstItem.TotalNetSalary); // 810 + 540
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
