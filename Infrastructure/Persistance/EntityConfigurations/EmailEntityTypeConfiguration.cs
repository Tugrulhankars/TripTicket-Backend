using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistance.EntityConfigurations;

public class EmailEntityTypeConfiguration:BaseEntityTypeConfiguration<Email>
{
    public override void Configure(EntityTypeBuilder<Email> builder)
    {
        base.Configure(builder);
        builder.Property(p => p.EmailFrom)
            .IsRequired();

        builder.Property(p => p.EmailTo)
            .IsRequired();

        builder.Property(p => p.Content)
            .IsRequired();

        builder.Property(p=>p.Body)
            .IsRequired();
    }
}
