using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations;

public class SeatEntityTypeConfiguration:BaseEntityTypeConfiguration<Seat>
{
    public override void Configure(EntityTypeBuilder<Seat> builder)
    {
        base.Configure(builder);

        builder.ToTable("Seats");

        builder.Property(p=>p.SeatNumber)
            .IsRequired();

        builder.Property(p => p.IsWindow)
            .IsRequired();

        builder.Property(p => p.IsAisle)
            .IsRequired();

        builder.HasOne(p => p.Bus)
            .WithMany(p => p.Seats)
            .HasForeignKey(p=>p.BusId);

       
    }
}
