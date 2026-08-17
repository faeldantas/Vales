using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vales.Domain.Entities;

namespace Vales.Infrastructure.Persistence.Configurations;

public class VoucherItemConfiguration : IEntityTypeConfiguration<VoucherItem>
{
    public void Configure(EntityTypeBuilder<VoucherItem> builder)
    {
        builder.ToTable("voucher_items");

        builder.HasKey(vi => vi.Id);

        builder.Property(vi => vi.VoucherId)
            .IsRequired();

        builder.Property(vi => vi.ItemName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(vi => vi.Description)
            .HasMaxLength(300);

        builder.Property(vi => vi.Value)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(vi => vi.Discount)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.HasIndex(vi => vi.VoucherId);
    }
}
