using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;
using dms.Domain.Commons;
using Microsoft.EntityFrameworkCore;

namespace dms.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Document> Documents { get; set; } = null!;
        public DbSet<Tag> Tags { get; set; } = null!;
        public DbSet<DocumentShare> DocumentShare { get; set; } = null!;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<AuditableEntity>();

            foreach (var entry in entries)
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTime.UtcNow;
                        //entry.Entity.CreatedBy = userService.GetUserId();
                        break;
                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTime.UtcNow;
                        //entry.Entity.UpdatedBy = userService.GetUserId();
                        break;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
