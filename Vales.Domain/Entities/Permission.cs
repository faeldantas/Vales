using Vales.Domain.Exceptions;

namespace Vales.Domain.Entities;

public class Permission
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }

    public ICollection<RolePermission> RolePermissions { get; private set; } = new List<RolePermission>();

    protected Permission()
    {
    }

    public Permission(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessValidationException("O nome da permissão é obrigatório.");

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description.Trim();
        CreatedAt = DateTime.UtcNow;
    }
}
