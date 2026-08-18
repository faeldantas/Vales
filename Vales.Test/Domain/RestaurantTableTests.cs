using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Domain;

public class RestaurantTableTests
{
    [Fact]
    public void Should_Create_Restaurant_Table_With_Valid_Data()
    {
        // Act
        var table = new RestaurantTable(1, "M01", "Mesa 01", "Salão", false, 4, 32.0, 30.0, "square");

        // Assert
        Assert.NotEqual(Guid.Empty, table.Id);
        Assert.Equal(1, table.TableNumber);
        Assert.Equal("M01", table.Code);
        Assert.Equal("Mesa 01", table.Label);
        Assert.Equal("Salão", table.Zone);
        Assert.False(table.IsExclusiveZone);
        Assert.Equal(4, table.Capacity);
        Assert.True(table.IsActive);
    }

    [Theory]
    [InlineData(0, "M01", "Mesa 01", "Salão")]
    [InlineData(-1, "M01", "Mesa 01", "Salão")]
    [InlineData(1, "", "Mesa 01", "Salão")]
    [InlineData(1, "M01", "", "Salão")]
    [InlineData(1, "M01", "Mesa 01", "")]
    public void Should_Throw_Exception_When_Required_Data_Is_Invalid(
        int tableNumber, string code, string label, string zone)
    {
        Assert.Throws<BusinessValidationException>(() =>
            new RestaurantTable(tableNumber, code, label, zone));
    }

    [Fact]
    public void Should_Activate_And_Deactivate_Table()
    {
        // Arrange
        var table = new RestaurantTable(20, "M20", "Mesa 20", "L Lado", true, 4, 83.0, 25.0, "round");

        // Act & Assert
        table.Deactivate();
        Assert.False(table.IsActive);

        table.Activate();
        Assert.True(table.IsActive);
    }
}
