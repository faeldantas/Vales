namespace Vales.Application.DTOs.Auth;

public class CreateUserRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public Guid? EmployeeId { get; set; }
    public List<string> Roles { get; set; } = new();
}
