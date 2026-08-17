namespace Vales.Application.DTOs.Employee;

public record UpdateEmployeeRequest(
    string Name,
    string Position,
    string Phone,
    decimal? BaseSalary = null
);
