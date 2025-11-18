using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.UseCases.Documents.Queries.GetUserDocuments;
using dms.Domain.Aggregates;

namespace dms.Application.Contracts.Repositories
{
    public interface IDocumentRepository : IRepository<Document>
    {
        Task<IEnumerable<DocumentDTO>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default);
        Task<IEnumerable<Document>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default);
        Task<IEnumerable<DocumentDTO>> GetPublicDocumentsAsync(CancellationToken cancellationToken = default);
        Task<DocumentDTO?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IEnumerable<DocumentDTO>> GetSharedWithUserAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
