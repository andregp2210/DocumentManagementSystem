using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using dms.Domain.Aggregates;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;

namespace dms.Application.Utilities
{
    public static class DocumentRepositoryExtensions
    {
        public static async Task<Document> GetByIdOrThrowAsync(
            this IDocumentRepository repository,
            Guid documentId,
            CancellationToken cancellationToken = default)
        {
            var document = await repository.GetAsync(documentId, cancellationToken);
            if (document is null)
                throw new DomainException(DocumentErrors.NotFound(documentId));

            return document;
        }

        
    }
}
