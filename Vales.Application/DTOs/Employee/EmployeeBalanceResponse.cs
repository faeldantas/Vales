namespace Vales.Application.DTOs.Employee;

public record EmployeeBalanceResponse(
    Guid EmployeeId,
    string EmployeeName,
    decimal BaseSalary,
    decimal FortnightAdvance,
    decimal MaxMonthlyLimit,
    decimal TotalSpent,
    decimal AvailableBalance
);
