namespace Vales.Application.DTOs.Employee;

public class EmployeeFilter
{
    public string? Search { get; set; }
    public string? Position { get; set; }
    public bool? ActiveOnly { get; set; } = true;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
