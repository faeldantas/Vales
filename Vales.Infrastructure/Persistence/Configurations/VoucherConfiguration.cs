using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vales.Domain.Entities;

namespace Vales.Infrastructure.Persistence.Configurations;

public class VoucherConfiguration : IEntityTypeConfiguration<Voucher>
{
    public void Configure(EntityTypeBuilder<Voucher> builder)
    {
        builder.ToTable("vouchers");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.EmployeeId)
            .IsRequired();

        builder.Property(v => v.IssueDate)
            .IsRequired();

        builder.Property(v => v.Notes)
            .HasMaxLength(500);

        builder.Property(v => v.IsClosed)
            .IsRequired();

        builder.Property(v => v.CreatedAt)
            .IsRequired();

        builder.HasOne(v => v.Employee)
            .WithMany(e => e.Vouchers)
            .HasForeignKey(v => v.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.Closing)
            .WithMany(c => c.Vouchers)
            .HasForeignKey(v => v.ClosingId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(v => v.Items)
            .WithOne(i => i.Voucher)
            .HasForeignKey(i => i.VoucherId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(v => v.EmployeeId);
        builder.HasIndex(v => v.IsClosed);
        builder.HasIndex(v => v.IssueDate);
    }
}
