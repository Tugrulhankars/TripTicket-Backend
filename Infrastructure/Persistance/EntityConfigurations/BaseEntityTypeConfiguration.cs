using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations;

public abstract class BaseEntityTypeConfiguration<TEntity>
    : IEntityTypeConfiguration<TEntity>
     where TEntity : BaseEntity
{
    public virtual void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b=>b.CreatedDate)
            .IsRequired();

        builder.Property(b => b.CreatedBy);

        builder.Property(b=>b.UpdatedBy);
        builder.Property(b=>b.UpdatedDate);

        builder.Property(b=>b.DeletedBy);
        builder.Property(b=>b.DeletedDate);

        builder.HasQueryFilter(b => !b.IsDeleted);

        builder.Property(b=>b.RawVersion);

    }
}
