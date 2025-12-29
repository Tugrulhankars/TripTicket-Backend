using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations;

public class PassengerEntityTypeConfiguration:BaseEntityTypeConfiguration<Passenger> 
{
    public override void Configure(EntityTypeBuilder<Passenger> builder)
    {
        base.Configure(builder);

        builder.ToTable("Passengers");

        builder.Property(p=>p.FirstName)
            .IsRequired();

        builder.Property(p => p.LastName)
            .IsRequired();

        builder.Property(p => p.TC)
            .HasMaxLength(11);

        builder.Property(p=>p.PassaportNumber);
        builder.Property(p => p.Email)
            .IsRequired();

        builder.HasIndex(p => p.Email)
            .IsUnique();

        builder.Property(p => p.PhoneNumber)
            .IsRequired()
            .HasMaxLength(11);

        builder.HasMany(p => p.Reservations)
            .WithOne(p => p.Passenger)
            .HasForeignKey(p => p.PassengerId);

        builder.HasIndex(p => p.TC)
           .IsUnique()
           .HasFilter("[TC] IS NOT NULL");

        builder.HasIndex(p => p.PassaportNumber)
            .IsUnique()
            .HasFilter("[PassaportNumber] IS NOT NULL");
    }
}
