using Vales.Domain.Exceptions;

namespace Vales.Domain.Entities;

public class Voucher
{
    public Guid Id { get; private set; }
    public Guid EmployeeId { get; private set; }
    public Employee Employee { get; private set; } = null!;

    public DateTime IssueDate { get; private set; }
    public string? Notes { get; private set; }

    public bool IsClosed { get; private set; }
    public Guid? ClosingId { get; private set; }
    public MonthlyClosing? Closing { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public ICollection<VoucherItem> Items { get; private set; } = new List<VoucherItem>();

    public decimal TotalValue => Items.Sum(i => i.Value);
    public decimal TotalDiscount => Items.Sum(i => i.Discount);
    public decimal NetTotal => Items.Sum(i => i.NetValue);

    protected Voucher()
    {
    }

    public Voucher(Guid employeeId, string? notes = null)
    {
        if (employeeId == Guid.Empty)
            throw new BusinessValidationException("O funcionário é obrigatório para emitir o vale.");

        Id = Guid.NewGuid();
        EmployeeId = employeeId;
        Notes = notes?.Trim();
        IssueDate = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;
        IsClosed = false;
    }

    public void AddItem(string itemName, string description, decimal value, decimal discount = 0m)
    {
        if (IsClosed)
            throw new BusinessValidationException("Não é possível adicionar itens a um vale já fechado.");

        var item = new VoucherItem(itemName, description, value, discount);
        Items.Add(item);
    }

    public void MarkAsClosed(Guid closingId)
    {
        if (closingId == Guid.Empty)
            throw new BusinessValidationException("O identificador do fechamento é inválido.");

        IsClosed = true;
        ClosingId = closingId;
    }
}
