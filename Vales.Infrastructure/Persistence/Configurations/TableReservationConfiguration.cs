using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vales.Domain.Entities;

namespace Vales.Infrastructure.Persistence.Configurations;

public class TableReservationConfiguration : IEntityTypeConfiguration<TableReservation>
{
    public void Configure(EntityTypeBuilder<TableReservation> builder)
    {
        builder.ToTable("table_reservations");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.CustomerName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(r => r.CustomerPhone)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.ReservationDate)
            .IsRequired();

        builder.Property(r => r.ReservationTime)
            .IsRequired();

        builder.Property(r => r.PartySize)
            .IsRequired()
            .HasDefaultValue(2);

        builder.Property(r => r.Zone)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(r => r.Status)
            .HasMaxLength(30)
            .IsRequired()
            .HasDefaultValue(ReservationStatuses.Confirmed);

        builder.Property(r => r.SpecialRequests)
            .HasMaxLength(500);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.Property(r => r.UpdatedAt);

        builder.HasOne(r => r.RestaurantTable)
            .WithMany(t => t.Reservations)
            .HasForeignKey(r => r.RestaurantTableId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(r => r.ReservationDate);
        builder.HasIndex(r => r.Zone);
        builder.HasIndex(r => r.Status);
        builder.HasIndex(r => r.RestaurantTableId);
    }
}
