namespace Vales.Domain.Constants;

public static class Roles
{
    public const string Administrator = "Administrador";
    public const string Manager = "Gerente";
    public const string Employee = "Funcionario";

    public static readonly IReadOnlyList<string> All = new[]
    {
        Administrator,
        Manager,
        Employee
    };
}
