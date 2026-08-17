using Moq;
using Vales.Application.DTOs.Closing;
using Vales.Application.Interfaces.Repositories;
using Vales.Application.Services;
using Vales.Domain.Entities;
using Vales.Domain.Exceptions;

namespace Vales.Test.Application;

public class ClosingServiceTests
{
    private readonly Mock<IClosingRepository> _closingRepoMock;
    private readonly Mock<IVoucherRepository> _voucherRepoMock;
    private readonly Mock<IEmployeeRepository> _employeeRepoMock;
    private readonly ClosingService _closingService;

    public ClosingServiceTests()
    {
        _closingRepoMock = new Mock<IClosingRepository>();
        _voucherRepoMock = new Mock<IVoucherRepository>();
        _employeeRepoMock = new Mock<IEmployeeRepository>();
        _closingService = new ClosingService(_closingRepoMock.Object, _voucherRepoMock.Object, _employeeRepoMock.Object);
    }

    [Fact]
    public async Task Should_Execute_Closing_And_Close_All_Vouchers()
    {
        // Arrange
        var employee = new Employee("João Silva", "Atendente", "88999999999");
        var voucher1 = new Voucher(employee.Id);
        voucher1.AddItem("Pastel", "Pastel", 100.00m, 0.00m);

        var voucher2 = new Voucher(employee.Id);
        voucher2.AddItem("Almoço", "Almoço", 170.00m, 0.00m);

        var openVouchers = new List<Voucher> { voucher1, voucher2 };

        _voucherRepoMock.Setup(r => r.GetAllOpenVouchersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(openVouchers);

        _employeeRepoMock.Setup(r => r.GetByIdAsync(employee.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(employee);

        _closingRepoMock.Setup(r => r.ExistsForYearMonthAsync(2026, 8, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new ExecuteClosingRequest
        {
            Year = 2026,
            Month = 8,
            Notes = "Fechamento Mensal Dia 5"
        };
        var userId = Guid.NewGuid();

        // Act
        var result = await _closingService.ExecuteClosingAsync(request, userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(270.00m, result.TotalAmountDeducted);
        Assert.Equal(1, result.TotalEmployeesCount);
        Assert.True(voucher1.IsClosed);
        Assert.True(voucher2.IsClosed);

        _closingRepoMock.Verify(r => r.AddAsync(It.IsAny<MonthlyClosing>(), It.IsAny<CancellationToken>()), Times.Once);
        _voucherRepoMock.Verify(r => r.UpdateRangeAsync(It.IsAny<IEnumerable<Voucher>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_Exception_When_No_Open_Vouchers_Exist_For_Closing()
    {
        // Arrange
        _voucherRepoMock.Setup(r => r.GetAllOpenVouchersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Voucher>());

        var request = new ExecuteClosingRequest { Year = 2026, Month = 8 };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessValidationException>(() => _closingService.ExecuteClosingAsync(request, Guid.NewGuid()));
    }

    [Fact]
    public async Task Should_Throw_Exception_When_Closing_Already_Exists_For_Competence()
    {
        // Arrange
        var employee = new Employee("João", "Atendente", "88999999999");
        var voucher = new Voucher(employee.Id);
        voucher.AddItem("Item", "Desc", 50m, 0m);

        _voucherRepoMock.Setup(r => r.GetAllOpenVouchersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Voucher> { voucher });

        _closingRepoMock.Setup(r => r.ExistsForYearMonthAsync(2026, 8, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new ExecuteClosingRequest { Year = 2026, Month = 8 };

        // Act & Assert
        await Assert.ThrowsAsync<BusinessValidationException>(() => _closingService.ExecuteClosingAsync(request, Guid.NewGuid()));
    }
}
