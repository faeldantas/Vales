using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vales.Domain.Entities;

namespace Vales.Infrastructure.Persistence.Configurations;

public class MonthlyClosingConfiguration : IEntityTypeConfiguration<MonthlyClosing>
{
    public void Configure(EntityTypeBuilder<MonthlyClosing> builder)
    {
        builder.ToTable("monthly_closings");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Year)
            .IsRequired();

        builder.Property(c => c.Month)
            .IsRequired();

        builder.Property(c => c.ClosingDate)
            .IsRequired();

        builder.Property(c => c.ClosedByUserId)
            .IsRequired();

        builder.Property(c => c.TotalBaseSalary)
            .IsRequired()
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);

        builder.Property(c => c.TotalAdvanceAmount)
            .IsRequired()
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);

        builder.Property(c => c.TotalAmountDeducted)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(c => c.TotalFinalPaymentAmount)
            .IsRequired()
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);

        builder.Property(c => c.TotalEmployeesCount)
            .IsRequired();

        builder.Property(c => c.TotalEmployeesWithDeductionsCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(c => c.Notes)
            .HasMaxLength(500);

        builder.HasOne(c => c.ClosedByUser)
            .WithMany()
            .HasForeignKey(c => c.ClosedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Items)
            .WithOne(i => i.MonthlyClosing)
            .HasForeignKey(i => i.MonthlyClosingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.Vouchers)
            .WithOne(v => v.Closing)
            .HasForeignKey(v => v.ClosingId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(c => new { c.Year, c.Month })
            .IsUnique();
    }
}
