using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;

namespace dms.Application.Contracts.Repositories
{
    public interface IDocumentShareRepository : IRepository<DocumentShare>
    {
        Task<IEnumerable<DocumentShare>> GetByDocumentIdAsync(Guid documentId, CancellationToken cancellationToken = default);
        Task<IEnumerable<DocumentShare>> GetBySharedWithUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
