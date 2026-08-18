using Microsoft.Extensions.Logging;
using Vales.Application.Interfaces.Services;
using Vales.Domain.Entities;
using Vales.Infrastructure.Persistence.Context;

namespace Vales.Infrastructure.Audit;

/// <summary>
/// Implementação do serviço de auditoria.
/// Persiste eventos de negócio na tabela audit_logs com contexto completo.
/// Falhas de auditoria são logadas mas NÃO propagam exceções (não bloqueiam operações de negócio).
/// </summary>
public class AuditService : IAuditService
{
    private readonly ValesDbContext _context;
    private readonly ILogger<AuditService> _logger;

    public AuditService(ValesDbContext context, ILogger<AuditService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task LogAsync(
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
        CancellationToken cancellationToken = default)
    {
        try
        {
            var auditLog = new AuditLog(
                action: action,
                isSuccess: isSuccess,
                userId: userId,
                userName: userName,
                entityType: entityType,
                entityId: entityId,
                ipAddress: ipAddress,
                userAgent: userAgent,
                details: details,
                errorCode: errorCode,
                errorMessage: errorMessage);

            _context.AuditLogs.Add(auditLog);
            await _context.SaveChangesAsync(cancellationToken);

            // Log estruturado paralelo via Serilog
            if (isSuccess)
            {
                _logger.LogInformation(
                    "[AUDIT] {Action} | User: {UserName} ({UserId}) | Entity: {EntityType}/{EntityId} | IP: {IpAddress}",
                    action, userName ?? "anonymous", userId, entityType ?? "—", entityId ?? "—", ipAddress ?? "—");
            }
            else
            {
                _logger.LogWarning(
                    "[AUDIT] {Action} FAILED | User: {UserName} ({UserId}) | ErrorCode: {ErrorCode} | Error: {ErrorMessage} | IP: {IpAddress}",
                    action, userName ?? "anonymous", userId, errorCode ?? "—", errorMessage ?? "—", ipAddress ?? "—");
            }
        }
        catch (Exception ex)
        {
            // Falha na auditoria NÃO deve derrubar a operação principal
            _logger.LogError(ex, "[AUDIT] Falha ao persistir log de auditoria para ação {Action}", action);
        }
    }
}
