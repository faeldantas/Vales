using Vales.Domain.Exceptions;

namespace Vales.Domain.Entities;

public class Employee
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Position { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public bool Active { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Navigation collections
    public ICollection<Voucher> Vouchers { get; private set; } = new List<Voucher>();

    // For EF Core
    protected Employee()
    {
    }

    public Employee(string name, string position, string phone)
    {
        Validate(name, position, phone);

        Id = Guid.NewGuid();
        Name = name.Trim();
        Position = position.Trim();
        Phone = phone.Trim();
        Active = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string position, string phone)
    {
        Validate(name, position, phone);

        Name = name.Trim();
        Position = position.Trim();
        Phone = phone.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Active = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        Active = true;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void Validate(string name, string position, string phone)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessValidationException("O nome do funcionário é obrigatório.");

        if (name.Trim().Length > 150)
            throw new BusinessValidationException("O nome do funcionário não pode exceder 150 caracteres.");

        if (string.IsNullOrWhiteSpace(position))
            throw new BusinessValidationException("O cargo (position) do funcionário é obrigatório.");

        if (position.Trim().Length > 100)
            throw new BusinessValidationException("O cargo não pode exceder 100 caracteres.");

        if (string.IsNullOrWhiteSpace(phone))
            throw new BusinessValidationException("O telefone do funcionário é obrigatório.");

        if (phone.Trim().Length > 20)
            throw new BusinessValidationException("O telefone não pode exceder 20 caracteres.");
    }
}