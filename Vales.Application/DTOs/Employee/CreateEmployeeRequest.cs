namespace Vales.Application.DTOs.Employee;

public record CreateEmployeeRequest(
    string Name,
    string Position,
    string Phone,
    decimal? BaseSalary = null
);
