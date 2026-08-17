namespace Vales.Application.DTOs.Employee;

public record EmployeeResponse(
    Guid Id,
    string Name,
    string Position,
    string Phone,
    decimal BaseSalary,
    decimal FortnightAdvance,
    bool Active,
    decimal CurrentMonthSpent,
    decimal AvailableBalance,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
