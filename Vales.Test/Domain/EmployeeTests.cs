using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Domain;

public class EmployeeTests
{
    [Fact]
    public void Should_Create_Employee_With_Valid_Data()
    {
        // Act
        var employee = new Employee("João Silva", "Atendente", "(88) 99999-9999");

        // Assert
        Assert.NotEqual(Guid.Empty, employee.Id);
        Assert.Equal("João Silva", employee.Name);
        Assert.Equal("Atendente", employee.Position);
        Assert.Equal("(88) 99999-9999", employee.Phone);
        Assert.True(employee.Active);
        Assert.True(employee.CreatedAt <= DateTime.UtcNow);
    }

    [Theory]
    [InlineData("", "Atendente", "123456789")]
    [InlineData("   ", "Atendente", "123456789")]
    [InlineData("João", "", "123456789")]
    [InlineData("João", "Atendente", "")]
    public void Should_Throw_Exception_When_Required_Fields_Are_Missing(string name, string position, string phone)
    {
        // Act & Assert
        Assert.Throws<BusinessValidationException>(() => new Employee(name, position, phone));
    }

    [Fact]
    public void Should_Update_Employee_Data()
    {
        // Arrange
        var employee = new Employee("João Silva", "Atendente", "(88) 99999-9999");

        // Act
        employee.Update("João Santos", "Caixa", "(88) 98888-8888");

        // Assert
        Assert.Equal("João Santos", employee.Name);
        Assert.Equal("Caixa", employee.Position);
        Assert.Equal("(88) 98888-8888", employee.Phone);
    }

    [Fact]
    public void Should_Deactivate_And_Activate_Employee()
    {
        // Arrange
        var employee = new Employee("João Silva", "Atendente", "(88) 99999-9999");

        // Act & Assert
        employee.Deactivate();
        Assert.False(employee.Active);

        employee.Activate();
        Assert.True(employee.Active);
    }
}
