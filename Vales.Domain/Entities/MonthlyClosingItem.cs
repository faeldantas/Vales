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
    public decimal TotalAmount { get; private set; }
    public int VouchersCount { get; private set; }

    protected MonthlyClosingItem()
    {
    }

    public MonthlyClosingItem(Guid employeeId, string employeeName, string employeePosition, decimal totalAmount, int vouchersCount)
    {
        if (employeeId == Guid.Empty)
            throw new BusinessValidationException("O funcionário é obrigatório no item do fechamento.");

        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        EmployeeName = employeeName.Trim();
        EmployeePosition = employeePosition.Trim();
        TotalAmount = totalAmount;
        VouchersCount = vouchersCount;
    }
}
