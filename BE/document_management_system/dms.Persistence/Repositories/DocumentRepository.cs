using System.Collections.Generic;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using dms.Application.UseCases.Documents.Queries.GetUserDocuments;
using dms.Contracts.Enums;
using dms.Domain.Aggregates;
using dms.Persistence.Utilitites.Projections;
using Microsoft.EntityFrameworkCore;

namespace dms.Persistence.Repositories
{
    public class DocumentRepository : EFRepository<Document>, IDocumentRepository
    {
        public DocumentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<DocumentDTO?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(d => d.Id == id)
                .Select(DocumentProjections.ToDocumentDTOLight())
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<IEnumerable<DocumentDTO>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(document => document.OwnerId == ownerId)
                .Select(DocumentProjections.ToDocumentDTOLight())
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<DocumentDTO>> GetPublicDocumentsAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(d => d.DocumentAccessType == DocumentAccessType.Public)
                .Select(DocumentProjections.ToDocumentDTOLight())
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<DocumentDTO>> GetSharedWithUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(d => d.Shares.Any(s => s.SharedWithUserId == userId))
                .Select(DocumentProjections.ToDocumentDTOLight())
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<Document>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await _dbSet.ToListAsync(cancellationToken);

            var searchLower = searchTerm.ToLower();

            return await _dbSet
                .Where(document =>
                    document.Title.ToLower().Contains(searchLower) ||
                    (document.Description != null && document.Description.ToLower().Contains(searchLower)) ||
                    document.ContentType.ToLower().Contains(searchLower) ||
                    document.Tags.Any(tag => tag.Value.ToLower().Contains(searchLower))
                )
                .ToListAsync(cancellationToken);

        }
    }
}
