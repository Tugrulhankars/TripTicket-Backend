using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations;

public class BusEntityTypeConfiguration : BaseEntityTypeConfiguration<Bus>
{
   
    public override void Configure(EntityTypeBuilder<Bus> builder)
    {
        base.Configure(builder);

        builder.ToTable("Buses");


        builder.Property(b => b.PlateNumber)
            .IsRequired()
            .HasMaxLength(15);

        builder.Property(b => b.SeatCount)
            .IsRequired();

        builder.Property(b => b.SeatDesign)
            .HasMaxLength(4);

        // Seats relation (One to Many)
        builder.HasMany(b => b.Seats)
            .WithOne(s => s.Bus)
            .HasForeignKey(s => s.BusId)
            .OnDelete(DeleteBehavior.Restrict);

        // Voyages relation (One to Many)
        builder.HasMany(b => b.Voyages)
            .WithOne(v => v.Bus)
            .HasForeignKey(v => v.BusId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
