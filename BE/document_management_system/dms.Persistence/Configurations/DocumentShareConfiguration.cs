using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace dms.Persistence.Configurations
{
    public class DocumentShareConfiguration : IEntityTypeConfiguration<DocumentShare>
    {
        public void Configure(EntityTypeBuilder<DocumentShare> builder)
        {
            builder.ToTable("DocumentShare");

            builder.HasKey(ds => ds.Id);
            builder.Property(ds => ds.Id);

            builder.Property(ds => ds.DocumentId)
                .IsRequired();

            builder.Property(ds => ds.SharedWithUserId)
                .IsRequired();

            builder.Property(ds => ds.Permission)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(ds => ds.CreatedBy).IsRequired();
            builder.Property(ds => ds.CreatedAt).IsRequired();
            builder.Property(ds => ds.UpdatedBy);
            builder.Property(ds => ds.UpdatedAt);
        }
    }
}
