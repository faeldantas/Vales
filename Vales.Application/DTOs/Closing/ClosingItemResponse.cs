namespace Vales.Application.DTOs.Closing;

public record ClosingItemResponse(
    Guid Id,
    Guid EmployeeId,
    string EmployeeName,
    string EmployeePosition,
    string EmployeePhone,
    decimal BaseSalary,
    decimal AdvanceAmount,
    decimal TotalAmount,
    decimal FinalPaymentAmount,
    decimal TotalNetSalary,
    int VouchersCount
);
