using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vales.Domain.Entities;

namespace Vales.Infrastructure.Persistence.Configurations;

public class MonthlyClosingItemConfiguration : IEntityTypeConfiguration<MonthlyClosingItem>
{
    public void Configure(EntityTypeBuilder<MonthlyClosingItem> builder)
    {
        builder.ToTable("monthly_closing_items");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.EmployeeName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(i => i.EmployeePosition)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(i => i.EmployeePhone)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue(string.Empty);

        builder.Property(i => i.BaseSalary)
            .IsRequired()
            .HasPrecision(18, 2)
            .HasDefaultValue(1620.00m);

        builder.Property(i => i.AdvanceAmount)
            .IsRequired()
            .HasPrecision(18, 2)
            .HasDefaultValue(810.00m);

        builder.Property(i => i.TotalAmount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(i => i.FinalPaymentAmount)
            .IsRequired()
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);

        builder.Property(i => i.VouchersCount)
            .IsRequired();

        builder.HasOne(i => i.Employee)
            .WithMany()
            .HasForeignKey(i => i.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => i.MonthlyClosingId);
        builder.HasIndex(i => i.EmployeeId);
    }
}
