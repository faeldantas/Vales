namespace Vales.Application.DTOs.Employee;

public class EmployeeBalanceResponse
{
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal MaxLimit { get; set; }
    public decimal TotalSpent { get; set; }
    public decimal AvailableBalance { get; set; }
    public int OpenVouchersCount { get; set; }
}
