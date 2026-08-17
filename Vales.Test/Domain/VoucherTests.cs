using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Domain;

public class VoucherTests
{
    [Fact]
    public void Should_Create_Voucher_And_Calculate_Net_Value_With_Discounts()
    {
        // Arrange
        var employeeId = Guid.NewGuid();
        var voucher = new Voucher(employeeId, "Almoço da equipe");

        // Act
        voucher.AddItem("Pastel de Carne", "Pastel especial", 20.00m, 2.00m); // Net = 18
        voucher.AddItem("Suco de Laranja", "Suco 500ml", 10.00m, 0.00m); // Net = 10

        // Assert
        Assert.NotEqual(Guid.Empty, voucher.Id);
        Assert.Equal(employeeId, voucher.EmployeeId);
        Assert.Equal(2, voucher.Items.Count);
        Assert.Equal(30.00m, voucher.TotalValue);
        Assert.Equal(2.00m, voucher.TotalDiscount);
        Assert.Equal(28.00m, voucher.NetTotal);
        Assert.False(voucher.IsClosed);
    }

    [Theory]
    [InlineData(20, 20)] // Discount equals value -> Invalid
    [InlineData(20, 25)] // Discount exceeds value -> Invalid
    [InlineData(20, -1)] // Negative discount -> Invalid
    [InlineData(0, 0)]   // Zero value -> Invalid
    public void Should_Throw_Exception_When_Item_Values_Or_Discounts_Are_Invalid(decimal value, decimal discount)
    {
        // Arrange
        var voucher = new Voucher(Guid.NewGuid());

        // Act & Assert
        Assert.Throws<BusinessValidationException>(() => voucher.AddItem("Item Teste", "Desc", value, discount));
    }

    [Fact]
    public void Should_Mark_Voucher_As_Closed()
    {
        // Arrange
        var voucher = new Voucher(Guid.NewGuid());
        var closingId = Guid.NewGuid();

        // Act
        voucher.MarkAsClosed(closingId);

        // Assert
        Assert.True(voucher.IsClosed);
        Assert.Equal(closingId, voucher.ClosingId);
    }
}
