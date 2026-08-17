using Vales.Domain.Exceptions;

namespace Vales.Domain.Entities;

public class VoucherItem
{
    public Guid Id { get; private set; }
    public Guid VoucherId { get; private set; }
    public Voucher Voucher { get; private set; } = null!;

    public string ItemName { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Value { get; private set; }
    public decimal Discount { get; private set; }
    public decimal NetValue => Value - Discount;

    protected VoucherItem()
    {
    }

    public VoucherItem(string itemName, string description, decimal value, decimal discount = 0m)
    {
        Validate(itemName, value, discount);

        Id = Guid.NewGuid();
        ItemName = itemName.Trim();
        Description = description?.Trim() ?? string.Empty;
        Value = value;
        Discount = discount;
    }

    private static void Validate(string itemName, decimal value, decimal discount)
    {
        if (string.IsNullOrWhiteSpace(itemName))
            throw new BusinessValidationException("O nome do item é obrigatório.");

        if (itemName.Trim().Length > 150)
            throw new BusinessValidationException("O nome do item não pode exceder 150 caracteres.");

        if (value <= 0)
            throw new BusinessValidationException("O valor do item deve ser maior que zero.");

        if (discount < 0)
            throw new BusinessValidationException("O desconto não pode ser negativo.");

        if (discount >= value)
            throw new BusinessValidationException("O desconto não pode ser igual ou superior ao valor do item.");
    }
}
