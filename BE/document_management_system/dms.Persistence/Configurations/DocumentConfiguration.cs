using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;
using dms.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace dms.Persistence.Configurations
{
    public class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.ToTable("Document");

            builder.HasKey(t => t.Id);
            builder.Property(d => d.Id);

            builder.Property(d => d.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(d => d.Description)
                .HasMaxLength(500);

            builder.Property(d => d.FileName)
                .IsRequired()
                .HasMaxLength(260);

            builder.Property(d => d.ContentType)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(d => d.FileContent)
                .IsRequired()
                .HasColumnType("varbinary(max)");

            builder.Property(d => d.DocumentAccessType)
                .IsRequired()
                .HasConversion<int>();

            builder.Property(d => d.OwnerId)
                .IsRequired();

            builder.ComplexProperty(d => d.FileInformation, fi =>
            {
                fi.Property(f => f.FileSizeBytes)
                    .IsRequired()
                    .HasColumnName("FileSizeBytes");

                fi.Property(f => f.ContentType)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("ContentType");

                fi.Property(f => f.FileName)
                    .IsRequired()
                    .HasMaxLength(260)
                    .HasColumnName("FileName");
            });

            builder.ToTable(t => t.HasCheckConstraint(
                "CK_Document_FileSizeBytes",
                "[FileSizeBytes] > 0 AND [FileSizeBytes] <= 10485760"
            ));

            builder.Navigation(d => d.Shares)
                .HasField("_shares")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Navigation(d => d.Tags)
                .HasField("_tags")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(d => d.Shares)
                .WithOne()
                .HasForeignKey(ds => ds.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(d => d.Tags)
                .WithMany()
                .UsingEntity<DocumentTag>(
                    j =>
                    {
                        j.ToTable("DocumentTag");
                        j.HasKey(dt => new { dt.DocumentId, dt.TagId });
                        j.Ignore(dt => dt.Id);

                        // Ignorar el Id heredado de AuditableEntity
                        j.Ignore(dt => dt.Id);

                        j.Property(dt => dt.CreatedBy).IsRequired();
                        j.Property(dt => dt.CreatedAt).IsRequired();
                        j.Property(dt => dt.UpdatedBy);
                        j.Property(dt => dt.UpdatedAt);
                    }
                );

            builder.Property(d => d.CreatedBy).IsRequired();
            builder.Property(d => d.CreatedAt).IsRequired();
            builder.Property(d => d.UpdatedBy);
            builder.Property(d => d.UpdatedAt);
        }
    }
}
