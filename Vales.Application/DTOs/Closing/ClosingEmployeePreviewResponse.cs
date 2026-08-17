namespace Vales.Application.DTOs.Closing;

public record ClosingEmployeePreviewResponse(
    Guid EmployeeId,
    string EmployeeName,
    string EmployeePosition,
    string EmployeePhone,
    decimal BaseSalary,
    decimal AdvanceAmount, // Pago no dia 20 (50%)
    decimal TotalAmountToDeduct, // Total de vales consumidos
    decimal FinalPaymentAmount, // Pago no dia 05 (AdvanceAmount - TotalAmountToDeduct)
    decimal TotalNetSalary, // Total líquido recebido no mês
    int VouchersCount
);
