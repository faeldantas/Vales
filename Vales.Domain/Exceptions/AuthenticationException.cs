namespace Vales.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando a autenticação falha.
/// Contém um ErrorCode semântico para distinção interna de causa (auditoria),
/// mas a mensagem exposta ao cliente é sempre genérica por segurança.
/// </summary>
public class AuthenticationException : DomainException
{
    public string ErrorCode { get; }

    private AuthenticationException(string errorCode, string message)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    /// <summary>Usuário não encontrado no sistema.</summary>
    public static AuthenticationException UserNotFound() =>
        new("user_not_found", "Credenciais inválidas. Verifique seu usuário e senha.");

    /// <summary>Senha incorreta para o usuário fornecido.</summary>
    public static AuthenticationException InvalidPassword() =>
        new("invalid_password", "Credenciais inválidas. Verifique seu usuário e senha.");

    /// <summary>Usuário existe mas está com a conta desativada.</summary>
    public static AuthenticationException AccountInactive() =>
        new("account_inactive", "Sua conta está inativa. Entre em contato com o administrador do sistema.");

    /// <summary>Campos obrigatórios não fornecidos.</summary>
    public static AuthenticationException MissingCredentials() =>
        new("missing_credentials", "Usuário e senha são obrigatórios.");
}
