namespace Vales.Domain.Constants;

public static class Permissions
{
    public const string EmployeeRead = "employee.read";
    public const string EmployeeCreate = "employee.create";
    public const string EmployeeUpdate = "employee.update";
    public const string EmployeeDeactivate = "employee.deactivate";

    public const string VoucherRead = "voucher.read";
    public const string VoucherReadOwn = "voucher.read.own";
    public const string VoucherCreate = "voucher.create";
    public const string VoucherClose = "voucher.close";

    public const string DashboardRead = "dashboard.read";
    public const string UserManage = "user.manage";

    public const string ReservationRead = "reservation.read";
    public const string ReservationCreate = "reservation.create";
    public const string ReservationUpdate = "reservation.update";
    public const string ReservationDelete = "reservation.delete";

    public static readonly IReadOnlyList<string> All = new[]
    {
        EmployeeRead,
        EmployeeCreate,
        EmployeeUpdate,
        EmployeeDeactivate,
        VoucherRead,
        VoucherReadOwn,
        VoucherCreate,
        VoucherClose,
        DashboardRead,
        UserManage,
        ReservationRead,
        ReservationCreate,
        ReservationUpdate,
        ReservationDelete
    };
}
