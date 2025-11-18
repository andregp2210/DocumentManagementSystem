using dms.Application.Contracts.Repositories;
using dms.Domain.Aggregates;
using Microsoft.EntityFrameworkCore;

namespace dms.Persistence.Repositories
{
    public class DocumentShareRepository : EFRepository<DocumentShare>, IDocumentShareRepository
    {

        public DocumentShareRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<DocumentShare>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(ds => ds.DocumentId == documentId)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<DocumentShare>> GetBySharedWithUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(ds => ds.SharedWithUserId == userId)
                .ToListAsync(cancellationToken);
        }
    }
}
