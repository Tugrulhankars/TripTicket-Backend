using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations;

public class TicketEntityTypeConfiguration:BaseEntityTypeConfiguration<Ticket>
{
    public override void Configure(EntityTypeBuilder<Ticket> builder)
    {
        base.Configure(builder);
        builder.ToTable("Tickets");

        // Properties
        builder.Property(x => x.TicketNo)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(x => x.TicketNo)
            .IsUnique();

        builder.Property(x => x.TicketPrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.QrCode)
            .IsRequired()
            .HasMaxLength(500);

        // Relationships

        // Reservation (optional)
        builder.HasOne(x => x.Reservation)
            .WithMany(r => r.Tickets)
            .HasForeignKey(x => x.ReservationId)
            .OnDelete(DeleteBehavior.SetNull);

        // Voyage (required)
        builder.HasOne(x => x.Voyage)
            .WithMany(v => v.Tickets)
            .HasForeignKey(x => x.VoyageId)
            .OnDelete(DeleteBehavior.Restrict);

        // Seat (required)
        builder.HasOne(x => x.Seat)
            .WithMany()
            .HasForeignKey(x => x.SeatId)
            .OnDelete(DeleteBehavior.Restrict);

        // Passenger (required)
        builder.HasOne(x => x.Passenger)
            .WithMany()
            .HasForeignKey(x => x.PassengerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Payment (required - One to Many: Payment has many Tickets)
        builder.HasOne(x => x.Payment)
            .WithMany(p => p.Ticket)
            .HasForeignKey(x => x.PaymentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
