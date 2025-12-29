using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations;

public class VoyageEntityTypeConfiguration: BaseEntityTypeConfiguration<Voyage>
{
    public override void Configure(EntityTypeBuilder<Voyage> builder)
    {
        base.Configure(builder);
        builder.ToTable("Voyages");

        // String alanlar
        builder.Property(x => x.SourceCity)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.DestinationCity)
            .IsRequired()
            .HasMaxLength(100);

        // Tarih ve saat alanları
        builder.Property(x => x.VoyageDate)
            .IsRequired();

        builder.Property(x => x.StartDate)
            .IsRequired();

        builder.Property(x => x.EndDate)
            .IsRequired();

        // Fiyat alanı
        builder.Property(x => x.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        // Enum mapping
        builder.Property(x => x.VoyageStatus)
            .HasConversion<int>()   // Enum int olarak saklanır
            .IsRequired();

        // Bus relation (Many to One)
        builder.HasOne(x => x.Bus)
            .WithMany(b => b.Voyages)
            .HasForeignKey(x => x.BusId)
            .OnDelete(DeleteBehavior.Restrict);

        // Reservations relation (One to Many)
        builder.HasMany(x => x.Reservations)
            .WithOne(r => r.Voyage)
            .HasForeignKey(r => r.VoyageId)
            .OnDelete(DeleteBehavior.Cascade);

        // Tickets relation (One to Many)
        builder.HasMany(x => x.Tickets)
            .WithOne(t => t.Voyage)
            .HasForeignKey(t => t.VoyageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
