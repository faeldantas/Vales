using Vales.Domain.Exceptions;

namespace Vales.Domain.Entities;

public class MonthlyClosing
{
    public Guid Id { get; private set; }
    public int Year { get; private set; }
    public int Month { get; private set; }
    public DateTime ClosingDate { get; private set; }
    public Guid ClosedByUserId { get; private set; }
    public User? ClosedByUser { get; private set; }

    public decimal TotalBaseSalary { get; private set; } // Folha bruta total
    public decimal TotalAdvanceAmount { get; private set; } // Total adiantamento dia 20 (50%)
    public decimal TotalAmountDeducted { get; private set; } // Total vales descontados
    public decimal TotalFinalPaymentAmount { get; private set; } // Total pago no dia 05
    public decimal TotalNetPayroll => TotalAdvanceAmount + TotalFinalPaymentAmount; // Total líquido da folha

    public int TotalEmployeesCount { get; private set; }
    public int TotalEmployeesWithDeductionsCount { get; private set; }
    public string? Notes { get; private set; }

    public ICollection<MonthlyClosingItem> Items { get; private set; } = new List<MonthlyClosingItem>();
    public ICollection<Voucher> Vouchers { get; private set; } = new List<Voucher>();

    protected MonthlyClosing()
    {
    }

    public MonthlyClosing(int year, int month, Guid closedByUserId, string? notes = null)
    {
        if (year < 2000 || year > 2100)
            throw new BusinessValidationException("Ano do fechamento inválido.");

        if (month < 1 || month > 12)
            throw new BusinessValidationException("Mês do fechamento inválido (deve ser entre 1 e 12).");

        if (closedByUserId == Guid.Empty)
            throw new BusinessValidationException("Usuário responsável pelo fechamento é obrigatório.");

        Id = Guid.NewGuid();
        Year = year;
        Month = month;
        ClosingDate = DateTime.UtcNow;
        ClosedByUserId = closedByUserId;
        Notes = notes?.Trim();
        TotalBaseSalary = 0m;
        TotalAdvanceAmount = 0m;
        TotalAmountDeducted = 0m;
        TotalFinalPaymentAmount = 0m;
        TotalEmployeesCount = 0;
        TotalEmployeesWithDeductionsCount = 0;
    }

    public void AddItem(
        Guid employeeId,
        string employeeName,
        string employeePosition,
        string employeePhone,
        decimal baseSalary,
        decimal advanceAmount,
        decimal totalAmount,
        int vouchersCount)
    {
        var item = new MonthlyClosingItem(
            employeeId,
            employeeName,
            employeePosition,
            employeePhone,
            baseSalary,
            advanceAmount,
            totalAmount,
            vouchersCount);

        Items.Add(item);
        TotalBaseSalary += baseSalary;
        TotalAdvanceAmount += advanceAmount;
        TotalAmountDeducted += totalAmount;
        TotalFinalPaymentAmount += item.FinalPaymentAmount;
        TotalEmployeesCount = Items.Count;

        if (totalAmount > 0)
        {
            TotalEmployeesWithDeductionsCount++;
        }
    }
}
