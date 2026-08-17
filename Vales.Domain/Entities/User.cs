using Vales.Domain.Exceptions;

namespace Vales.Domain.Entities;

public class User
{
    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public Guid? EmployeeId { get; private set; }
    public Employee? Employee { get; private set; }
    public bool Active { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    protected User()
    {
    }

    public User(string username, string email, string passwordHash, string fullName, Guid? employeeId = null)
    {
        Validate(username, email, passwordHash, fullName);

        Id = Guid.NewGuid();
        Username = username.Trim().ToLowerInvariant();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        FullName = fullName.Trim();
        EmployeeId = employeeId;
        Active = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePassword(string newPasswordHash)
    {
        if (string.IsNullOrWhiteSpace(newPasswordHash))
            throw new BusinessValidationException("O hash da senha não pode ser vazio.");

        PasswordHash = newPasswordHash;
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

    private static void Validate(string username, string email, string passwordHash, string fullName)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new BusinessValidationException("O nome de usuário (username) é obrigatório.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new BusinessValidationException("E-mail inválido.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new BusinessValidationException("A senha é obrigatória.");

        if (string.IsNullOrWhiteSpace(fullName))
            throw new BusinessValidationException("O nome completo é obrigatório.");
    }
}
