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
    public class TagConfiguration : IEntityTypeConfiguration<Tag>
    {
        public void Configure(EntityTypeBuilder<Tag> builder)
        {
            builder.ToTable("Tag");

            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id);

            builder.Property(t => t.Value)
                .IsRequired()
                .HasMaxLength(15);

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Tag_ValueLength",
                "LEN([Value]) > 0"
            ));
            
            builder.Property(ds => ds.CreatedBy).IsRequired();
            builder.Property(ds => ds.CreatedAt).IsRequired();
            builder.Property(ds => ds.UpdatedBy);
            builder.Property(ds => ds.UpdatedAt);
        }
    }
}
