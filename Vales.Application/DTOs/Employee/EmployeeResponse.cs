namespace Vales.Application.DTOs.Employee;

public class EmployeeResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool Active { get; set; }
    public decimal CurrentMonthSpent { get; set; }
    public decimal AvailableBalance { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
