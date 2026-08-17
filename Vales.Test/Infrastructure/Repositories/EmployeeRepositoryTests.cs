using Microsoft.EntityFrameworkCore;
using Vales.Domain.Entities;
using Vales.Infrastructure.Persistence.Context;
using Vales.Infrastructure.Persistence.Repositories;

namespace Vales.Test.Infrastructure.Repositories;

public class EmployeeRepositoryTests
{
    private static ValesDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ValesDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new ValesDbContext(options);
    }

    [Fact]
    public async Task Should_Add_And_Retrieve_Employee()
    {
        // Arrange
        await using var context = CreateInMemoryContext();
        var repository = new EmployeeRepository(context);

        var employee = new Employee("Carlos Silva", "Cozinheiro", "88999991111");

        // Act
        await repository.AddAsync(employee);
        var retrieved = await repository.GetByIdAsync(employee.Id);

        // Assert
        Assert.NotNull(retrieved);
        Assert.Equal("Carlos Silva", retrieved.Name);
        Assert.Equal("Cozinheiro", retrieved.Position);
        Assert.True(retrieved.Active);
    }

    [Fact]
    public async Task Should_Filter_Employees_By_Search_And_Position()
    {
        // Arrange
        await using var context = CreateInMemoryContext();
        var repository = new EmployeeRepository(context);

        await repository.AddAsync(new Employee("Carlos Silva", "Cozinheiro", "88999991111"));
        await repository.AddAsync(new Employee("Ana Clara", "Atendente", "88999992222"));
        await repository.AddAsync(new Employee("Marcos Souza", "Cozinheiro", "88999993333"));

        // Act
        var result = await repository.GetAllAsync(activeOnly: true, search: "Carlos", position: null);
        var cozinheiros = await repository.GetAllAsync(activeOnly: true, search: null, position: "Cozinheiro");

        // Assert
        Assert.Single(result);
        Assert.Equal("Carlos Silva", result[0].Name);
        Assert.Equal(2, cozinheiros.Count);
    }
}