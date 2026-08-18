namespace Vales.Application.Interfaces.Services;

/// <summary>
/// Serviço de auditoria: persiste trilha de ações de negócio no banco de dados.
/// Injetado nos Application Services para registro contextual.
/// </summary>
public interface IAuditService
{
    Task LogAsync(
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
        string? errorMessage = null,
        CancellationToken cancellationToken = default);
}
