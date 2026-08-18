using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vales.Domain.Entities;

namespace Vales.Infrastructure.Persistence.Configurations;

public class RestaurantTableConfiguration : IEntityTypeConfiguration<RestaurantTable>
{
    public void Configure(EntityTypeBuilder<RestaurantTable> builder)
    {
        builder.ToTable("restaurant_tables");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.TableNumber)
            .IsRequired();

        builder.Property(t => t.Code)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(t => t.Label)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(t => t.Zone)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(t => t.IsExclusiveZone)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(t => t.Capacity)
            .IsRequired()
            .HasDefaultValue(4);

        builder.Property(t => t.PositionX)
            .IsRequired()
            .HasDefaultValue(0.0);

        builder.Property(t => t.PositionY)
            .IsRequired()
            .HasDefaultValue(0.0);

        builder.Property(t => t.Shape)
            .HasMaxLength(30)
            .IsRequired()
            .HasDefaultValue("square");

        builder.Property(t => t.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(t => t.CreatedAt)
            .IsRequired();

        builder.HasIndex(t => t.TableNumber).IsUnique();
        builder.HasIndex(t => t.Code).IsUnique();
        builder.HasIndex(t => t.Zone);
        builder.HasIndex(t => t.IsActive);
    }
}
