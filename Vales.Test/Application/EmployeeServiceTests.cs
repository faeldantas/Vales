using Moq;
using Vales.Application.DTOs.Employee;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Services;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Application;

public class EmployeeServiceTests
{
    private readonly Mock<IEmployeeRepository> _employeeRepoMock;
    private readonly Mock<IVoucherRepository> _voucherRepoMock;
    private readonly EmployeeService _employeeService;

    public EmployeeServiceTests()
    {
        _employeeRepoMock = new Mock<IEmployeeRepository>();
        _voucherRepoMock = new Mock<IVoucherRepository>();
        _employeeService = new EmployeeService(_employeeRepoMock.Object, _voucherRepoMock.Object);
    }

    [Fact]
    public async Task Should_Create_Employee_And_Return_Response()
    {
        // Arrange
        var request = new CreateEmployeeRequest
        {
            Name = "João Silva",
            Position = "Atendente",
            Phone = "(88) 99999-9999"
        };

        // Act
        var response = await _employeeService.CreateAsync(request);

        // Assert
        Assert.NotNull(response);
        Assert.Equal("João Silva", response.Name);
        Assert.Equal("Atendente", response.Position);
        Assert.Equal(500.00m, response.AvailableBalance);
        Assert.Equal(0.00m, response.CurrentMonthSpent);
        _employeeRepoMock.Verify(r => r.AddAsync(It.IsAny<Employee>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Get_Employee_Balance_Correctly()
    {
        // Arrange
        var employee = new Employee("João", "Atendente", "88999999999");
        _employeeRepoMock.Setup(r => r.GetByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        _voucherRepoMock.Setup(r => r.GetCurrentOpenPeriodSpentByEmployeeIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(180.00m);

        _voucherRepoMock.Setup(r => r.GetOpenVouchersByEmployeeIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Voucher> { new Voucher(employee.Id) });

        // Act
        var balance = await _employeeService.GetBalanceAsync(employee.Id);

        // Assert
        Assert.NotNull(balance);
        Assert.Equal(500.00m, balance.MaxLimit);
        Assert.Equal(180.00m, balance.TotalSpent);
        Assert.Equal(320.00m, balance.AvailableBalance);
    }

    [Fact]
    public async Task Should_Deactivate_Employee()
    {
        // Arrange
        var employee = new Employee("João", "Atendente", "88999999999");
        _employeeRepoMock.Setup(r => r.GetByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        // Act
        await _employeeService.DeactivateAsync(employee.Id);

        // Assert
        Assert.False(employee.Active);
        _employeeRepoMock.Verify(r => r.UpdateAsync(employee, It.IsAny<CancellationToken>()), Times.Once);
    }
}
