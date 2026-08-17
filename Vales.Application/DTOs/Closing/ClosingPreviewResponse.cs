namespace Vales.Application.DTOs.Closing;

public record ClosingPreviewResponse(
    int Year,
    int Month,
    decimal TotalBaseSalary, // Total da folha bruta
    decimal TotalAdvanceAmount, // Total da folha na quinzena (dia 20 - 50%)
    decimal TotalAmountToDeduct, // Total de vales descontados
    decimal TotalFinalPaymentAmount, // Total a pagar no dia 05
    decimal TotalNetPayroll, // Total líquido da folha
    int TotalEmployeesCount, // Total de funcionários na folha
    int TotalEmployeesWithDeductionsCount, // Funcionários com desconto de vale
    int TotalVouchersCount,
    List<ClosingEmployeePreviewResponse> Employees
);
