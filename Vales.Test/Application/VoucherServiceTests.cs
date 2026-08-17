using Moq;
using Vales.Application.DTOs.Voucher;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Services;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Application;

public class VoucherServiceTests
{
    private readonly Mock<IVoucherRepository> _voucherRepoMock;
    private readonly Mock<IEmployeeRepository> _employeeRepoMock;
    private readonly VoucherService _voucherService;

    public VoucherServiceTests()
    {
        _voucherRepoMock = new Mock<IVoucherRepository>();
        _employeeRepoMock = new Mock<IEmployeeRepository>();
        _voucherService = new VoucherService(_voucherRepoMock.Object, _employeeRepoMock.Object);
    }

    [Fact]
    public async Task Should_Create_Voucher_When_Under_Limit()
    {
        // Arrange
        var employee = new Employee("João", "Atendente", "88999999999");
        _employeeRepoMock.Setup(r => r.GetByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        // Employee currently spent R$ 260
        _voucherRepoMock.Setup(r => r.GetCurrentOpenPeriodSpentByEmployeeIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(260.00m);

        var request = new CreateVoucherRequest
        {
            EmployeeId = employee.Id,
            Notes = "Lanche",
            Items = new List<VoucherItemRequest>
            {
                new() { ItemName = "Refeição", Value = 100.00m, Discount = 10.00m } // Net = 90
            }
        };

        // Act
        // 260 + 90 = 350 (<= 500) -> Allowed
        var result = await _voucherService.CreateAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(90.00m, result.NetTotal);
        _voucherRepoMock.Verify(r => r.AddAsync(It.IsAny<Voucher>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_VoucherLimitExceededException_When_Limit_Of_500_Is_Exceeded()
    {
        // Arrange
        var employee = new Employee("João", "Atendente", "88999999999");
        _employeeRepoMock.Setup(r => r.GetByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        // Employee already spent R$ 260
        _voucherRepoMock.Setup(r => r.GetCurrentOpenPeriodSpentByEmployeeIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(260.00m);

        // Trying to spend R$ 300 (260 + 300 = 560 > 500)
        var request = new CreateVoucherRequest
        {
            EmployeeId = employee.Id,
            Items = new List<VoucherItemRequest>
            {
                new() { ItemName = "Item Caro", Value = 300.00m, Discount = 0.00m }
            }
        };

        // Act & Assert
        var ex = await Assert.ThrowsAsync<VoucherLimitExceededException>(() => _voucherService.CreateAsync(request));
        Assert.Equal(300.00m, ex.AttemptedAmount);
        Assert.Equal(260.00m, ex.CurrentBalance);
        Assert.Equal(500.00m, ex.MaxLimit);
        Assert.Equal(240.00m, ex.AvailableBalance);
    }

    [Fact]
    public async Task Should_Throw_Exception_When_Employee_Is_Inactive()
    {
        // Arrange
        var employee = new Employee("João", "Atendente", "88999999999");
        employee.Deactivate();

        _employeeRepoMock.Setup(r => r.GetByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        var request = new CreateVoucherRequest
        {
            EmployeeId = employee.Id,
            Items = new List<VoucherItemRequest>
            {
                new() { ItemName = "Refeição", Value = 20.00m, Discount = 0m }
            }
        };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessValidationException>(() => _voucherService.CreateAsync(request));
    }
}
