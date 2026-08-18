using Microsoft.EntityFrameworkCore;
using Vales.Domain.Entities;

namespace Vales.Infrastructure.Persistence.Context;

public class ValesDbContext : DbContext
{
    public ValesDbContext(DbContextOptions<ValesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<VoucherItem> VoucherItems => Set<VoucherItem>();
    public DbSet<MonthlyClosing> MonthlyClosings => Set<MonthlyClosing>();
    public DbSet<MonthlyClosingItem> MonthlyClosingItems => Set<MonthlyClosingItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<RestaurantTable> RestaurantTables => Set<RestaurantTable>();
    public DbSet<TableReservation> Reservations => Set<TableReservation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ValesDbContext).Assembly);
    }
}