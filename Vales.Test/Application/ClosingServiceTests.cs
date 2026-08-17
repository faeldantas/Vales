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
    private readonly Mock<IUserRepository> _userRepoMock;
    private readonly Mock<IEmployeeRepository> _employeeRepoMock;
    private readonly ClosingService _closingService;

    public ClosingServiceTests()
    {
        _closingRepoMock = new Mock<IClosingRepository>();
        _voucherRepoMock = new Mock<IVoucherRepository>();
        _userRepoMock = new Mock<IUserRepository>();
        _employeeRepoMock = new Mock<IEmployeeRepository>();
        _closingService = new ClosingService(
            _closingRepoMock.Object,
            _voucherRepoMock.Object,
            _userRepoMock.Object,
            _employeeRepoMock.Object);
    }

    [Fact]
    public async Task Should_Execute_Closing_And_Consolidate_Full_Payroll_For_All_Employees()
    {
        // Arrange
        var employee1 = new Employee("João Silva", "Atendente", "88999999999", 1620.00m);
        var employee2 = new Employee("Maria Santos", "Cozinheira", "88988888888", 1620.00m);

        var voucher1 = new Voucher(employee1.Id);
        voucher1.AddItem("Pastel", "Pastel", 100.00m, 0.00m);

        var voucher2 = new Voucher(employee1.Id);
        voucher2.AddItem("Almoço", "Almoço", 170.00m, 0.00m);

        var openVouchers = new List<Voucher> { voucher1, voucher2 };

        _employeeRepoMock.Setup(r => r.GetAllAsync(true, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Employee> { employee1, employee2 });

        _voucherRepoMock.Setup(r => r.GetAllOpenVouchersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(openVouchers);

        _closingRepoMock.Setup(r => r.ExistsForYearMonthAsync(2026, 8, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var userId = Guid.NewGuid();
        var user = new User("admin", "admin@vales.local", "Admin Geral", "hash");
        _userRepoMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var request = new ExecuteClosingRequest(2026, 8, "Fechamento Folha Geral");

        // Act
        var result = await _closingService.ExecuteClosingAsync(request, userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(3240.00m, result.TotalBaseSalary); // 1620 + 1620
        Assert.Equal(1620.00m, result.TotalAdvanceAmount); // 810 + 810 (Dia 20)
        Assert.Equal(270.00m, result.TotalAmountDeducted); // 270 (João) + 0 (Maria)
        Assert.Equal(1350.00m, result.TotalFinalPaymentAmount); // 540 (João) + 810 (Maria)
        Assert.Equal(2970.00m, result.TotalNetPayroll); // 1620 + 1350
        Assert.Equal(2, result.TotalEmployeesCount);
        Assert.Equal(1, result.TotalEmployeesWithDeductionsCount);
        Assert.True(voucher1.IsClosed);
        Assert.True(voucher2.IsClosed);

        _closingRepoMock.Verify(r => r.AddAsync(It.IsAny<MonthlyClosing>(), It.IsAny<CancellationToken>()), Times.Once);
        _voucherRepoMock.Verify(r => r.UpdateRangeAsync(It.IsAny<IEnumerable<Voucher>>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_Exception_When_No_Active_Employees_Exist_For_Closing()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User("admin", "admin@vales.local", "Admin Geral", "hash");
        _userRepoMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _employeeRepoMock.Setup(r => r.GetAllAsync(true, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Employee>());

        var request = new ExecuteClosingRequest(2026, 8, null);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessValidationException>(() => _closingService.ExecuteClosingAsync(request, userId));
    }

    [Fact]
    public async Task Should_Throw_Exception_When_Closing_Already_Exists_For_Competence()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = new User("admin", "admin@vales.local", "Admin Geral", "hash");
        _userRepoMock.Setup(r => r.GetByIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _closingRepoMock.Setup(r => r.ExistsForYearMonthAsync(2026, 8, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new ExecuteClosingRequest(2026, 8, null);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessValidationException>(() => _closingService.ExecuteClosingAsync(request, userId));
    }
}
