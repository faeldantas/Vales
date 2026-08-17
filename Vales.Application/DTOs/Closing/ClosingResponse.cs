namespace Vales.Application.DTOs.Closing;

public record ClosingResponse(
    Guid Id,
    int Year,
    int Month,
    DateTime ClosingDate,
    Guid ClosedByUserId,
    string ClosedByUserName,
    decimal TotalBaseSalary,
    decimal TotalAdvanceAmount,
    decimal TotalAmountDeducted,
    decimal TotalFinalPaymentAmount,
    decimal TotalNetPayroll,
    int TotalEmployeesCount,
    int TotalEmployeesWithDeductionsCount,
    string? Notes,
    List<ClosingItemResponse>? Items
);
