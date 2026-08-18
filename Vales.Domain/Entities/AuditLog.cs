namespace Vales.Domain.Entities;

/// <summary>
/// Trilha de auditoria persistida no banco de dados.
/// Registra todas as ações relevantes de negócio com contexto completo
/// para fins de conformidade, rastreabilidade e investigação de incidentes.
/// </summary>
public class AuditLog
{
    public Guid Id { get; private set; }
    public DateTime Timestamp { get; private set; }

    // Contexto do usuário (pode ser nulo em ações anônimas como tentativas de login falhas)
    public Guid? UserId { get; private set; }
    public string? UserName { get; private set; }

    // Ação realizada
    public string Action { get; private set; } = string.Empty;

    // Entidade afetada (opcional)
    public string? EntityType { get; private set; }
    public string? EntityId { get; private set; }

    // Contexto da requisição
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }

    // Resultado
    public bool IsSuccess { get; private set; }
    public string? ErrorCode { get; private set; }
    public string? ErrorMessage { get; private set; }

    // Detalhes extras em JSON (valores relevantes da operação)
    public string? Details { get; private set; }

    protected AuditLog() { }

    public AuditLog(
        string action,
        bool isSuccess,
        Guid? userId = null,
        string? userName = null,
        string? entityType = null,
        string? entityId = null,
        string? ipAddress = null,
        string? userAgent = null,
        string? details = null,
        string? errorCode = null,
        string? errorMessage = null)
    {
        Id = Guid.NewGuid();
        Timestamp = DateTime.UtcNow;
        Action = action;
        IsSuccess = isSuccess;
        UserId = userId;
        UserName = userName;
        EntityType = entityType;
        EntityId = entityId;
        IpAddress = ipAddress;
        UserAgent = userAgent;
        Details = details;
        ErrorCode = errorCode;
        ErrorMessage = errorMessage;
    }
}
