namespace Vales.Domain.Constants;

/// <summary>
/// Constantes de ações de auditoria utilizadas para identificar eventos no sistema.
/// Seguem o padrão: {entidade}.{ação}[.{resultado_ou_subtipo}]
/// </summary>
public static class AuditActions
{
    // Autenticação
    public const string AuthLoginSuccess  = "auth.login.success";
    public const string AuthLoginFailed   = "auth.login.failed";
    public const string AuthUserCreated   = "auth.user.created";

    // Funcionários
    public const string EmployeeCreated    = "employee.created";
    public const string EmployeeUpdated    = "employee.updated";
    public const string EmployeeDeactivated = "employee.deactivated";

    // Vales
    public const string VoucherCreated           = "voucher.created";
    public const string VoucherCreateLimitExceeded = "voucher.create.limit_exceeded";

    // Fechamento
    public const string ClosingExecuted = "closing.executed";

    // Reservas de Mesa
    public const string ReservationCreated        = "reservation.created";
    public const string ReservationUpdated        = "reservation.updated";
    public const string ReservationStatusChanged  = "reservation.status_changed";
    public const string ReservationCancelled      = "reservation.cancelled";
    public const string ReservationConflict       = "reservation.conflict_attempted";
}
