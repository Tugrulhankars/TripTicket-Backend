using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations;

public class ReservationEntityTypeConfiguration:BaseEntityTypeConfiguration<Reservation>
{
    public override void Configure(EntityTypeBuilder<Reservation> builder)
    {
        // BaseEntity alanları (Id, RawVersion, IsDeleted vs.)
        base.Configure(builder);

        builder.ToTable("Reservations");

        // Tarih alanları
        builder.Property(r => r.ReservedDate)
            .IsRequired();

        builder.Property(r => r.ExpiresDate)
            .IsRequired();

        // Enum → int olarak maplenir
        builder.Property(r => r.ReservationStatus)
            .HasConversion<int>()
            .IsRequired();

        // Voyage (Zorunlu)
        builder.HasOne(r => r.Voyage)
            .WithMany(v => v.Reservations)
            .HasForeignKey(r => r.VoyageId)
            .OnDelete(DeleteBehavior.Restrict);

        // Passenger (Zorunlu)
        builder.HasOne(r => r.Passenger)
            .WithMany(p => p.Reservations)
            .HasForeignKey(r => r.PassengerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seat (Opsiyonel — çoklu seat rezervasyonuna göre)
        builder.HasOne(r => r.Seat)
            .WithMany()
            .HasForeignKey(r => r.SeatId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);

        // Reservation 1 --- * Ticket
        builder.HasMany(r => r.Tickets)
            .WithOne(t => t.Reservation)
            .HasForeignKey(t => t.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);

        // Reservation 1 --- 0..1 Payment (optional - One to One)
        // Reservation principal entity, Payment dependent entity
        // Foreign key: Reservation.PaymentId -> Payment.Id
        builder.HasOne(r => r.Payment)
            .WithOne(p => p.Reservation)
            .HasForeignKey<Reservation>(r => r.PaymentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
