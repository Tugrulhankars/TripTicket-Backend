using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations;

public class PaymentEntityTypeConfiguration:BaseEntityTypeConfiguration<Payment>
{
    public override void Configure(EntityTypeBuilder<Payment> builder)
    {
        base.Configure(builder);

        builder.ToTable("Payments");

        builder.Property(p=>p.Amount)
            .IsRequired();

        builder.Property(p => p.Currency)
           .IsRequired()
           .HasMaxLength(3)
           .HasDefaultValue("TRY");

        builder.Property(p => p.PaymentMethod)
            .IsRequired();

        builder.Property(p => p.Status)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(p => p.TransactionId)
            .HasMaxLength(100);

        builder.Property(p => p.Provider)
            .HasMaxLength(100);

        builder.Property(p => p.PaidAt)
            .IsRequired(false);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        // Ticket ile ilişki (One to Many: Payment has many Tickets)
        builder.HasMany(p => p.Ticket)
            .WithOne(t => t.Payment)
            .HasForeignKey(t => t.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);


        // Reservation ile ilişki (Opsiyonel - One to One)
        // İlişki Reservation konfigürasyonunda tanımlı (Reservation.PaymentId -> Payment.Id)
        // Payment'taki ReservationId ve Reservation navigation property'leri ignore edilir
        // çünkü foreign key Reservation tarafında ve ilişki sadece Reservation konfigürasyonunda tanımlı
        builder.Ignore(p => p.Reservation);

        // Performans + uniqueness için indexler
        builder.HasIndex(p => p.TransactionId)
            .IsUnique()
            .HasFilter("[TransactionId] IS NOT NULL");

    }
}
