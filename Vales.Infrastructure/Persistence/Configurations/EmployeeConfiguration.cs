using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vales.Domain.Entities;

namespace Vales.Infrastructure.Persistence.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("employees");

        builder.HasKey(employee => employee.Id);

        builder.Property(employee => employee.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(employee => employee.Position)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(employee => employee.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(employee => employee.BaseSalary)
            .IsRequired()
            .HasPrecision(18, 2)
            .HasDefaultValue(1620.00m);

        builder.Property(employee => employee.Active)
            .IsRequired();

        builder.Property(employee => employee.CreatedAt)
            .IsRequired();

        builder.Property(employee => employee.UpdatedAt)
            .IsRequired();

        builder.HasMany(employee => employee.Vouchers)
            .WithOne(v => v.Employee)
            .HasForeignKey(v => v.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(employee => employee.Position);
        builder.HasIndex(employee => employee.Active);
    }
}