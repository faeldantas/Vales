using Vales.Domain.Exceptions;

namespace Vales.Domain.Entities;

public class MonthlyClosingItem
{
    public Guid Id { get; private set; }
    public Guid MonthlyClosingId { get; private set; }
    public MonthlyClosing MonthlyClosing { get; private set; } = null!;

    public Guid EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;

    public string EmployeeName { get; private set; } = string.Empty;
    public string EmployeePosition { get; private set; } = string.Empty;
    public string EmployeePhone { get; private set; } = string.Empty;
    public decimal BaseSalary { get; private set; }
    public decimal AdvanceAmount { get; private set; } // Pago no dia 20 (50%)
    public decimal TotalAmount { get; private set; } // Total de vales descontados
    public decimal FinalPaymentAmount { get; private set; } // Pago no dia 05 (AdvanceAmount - TotalAmount)
    public decimal TotalNetSalary => AdvanceAmount + FinalPaymentAmount; // Total líquido recebido no mês
    public int VouchersCount { get; private set; }

    protected MonthlyClosingItem()
    {
    }

    public MonthlyClosingItem(
        Guid employeeId,
        string employeeName,
        string employeePosition,
        string employeePhone,
        decimal baseSalary,
        decimal advanceAmount,
        decimal totalAmount,
        int vouchersCount)
    {
        if (employeeId == Guid.Empty)
            throw new BusinessValidationException("O funcionário é obrigatório no item do fechamento.");

        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        EmployeeName = employeeName.Trim();
        EmployeePosition = employeePosition.Trim();
        EmployeePhone = employeePhone.Trim();
        BaseSalary = baseSalary;
        AdvanceAmount = advanceAmount;
        TotalAmount = totalAmount;
        FinalPaymentAmount = Math.Max(0m, advanceAmount - totalAmount);
        VouchersCount = vouchersCount;
    }
}
