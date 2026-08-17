using Microsoft.EntityFrameworkCore;
using Vales.Domain.Entities;
using Vales.Infrastructure.Persistence.Context;
using Vales.Infrastructure.Persistence.Repositories;

namespace Vales.Test.Infrastructure.Repositories;

public class VoucherRepositoryTests
{
    private static ValesDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ValesDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ValesDbContext(options);
    }

    [Fact]
    public async Task Should_Add_Voucher_And_Calculate_Open_Period_Spent()
    {
        // Arrange
        await using var context = CreateInMemoryContext();
        var empRepo = new EmployeeRepository(context);
        var voucherRepo = new VoucherRepository(context);

        var employee = new Employee("João", "Atendente", "88999999999");
        await empRepo.AddAsync(employee);

        var voucher1 = new Voucher(employee.Id);
        voucher1.AddItem("Pastel", "Pastel de Carne", 20.00m, 2.00m); // Net = 18.00
        await voucherRepo.AddAsync(voucher1);

        var voucher2 = new Voucher(employee.Id);
        voucher2.AddItem("Almoço", "Prato Executivo", 50.00m, 0.00m); // Net = 50.00
        await voucherRepo.AddAsync(voucher2);

        // Act
        var spent = await voucherRepo.GetCurrentOpenPeriodSpentByEmployeeIdAsync(employee.Id);
        var openVouchers = await voucherRepo.GetOpenVouchersByEmployeeIdAsync(employee.Id);

        // Assert
        Assert.Equal(68.00m, spent);
        Assert.Equal(2, openVouchers.Count);
    }
}
