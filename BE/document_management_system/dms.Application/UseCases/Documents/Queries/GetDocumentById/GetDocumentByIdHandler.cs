using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using dms.Application.UseCases.Documents.Queries.GetUserDocuments;
using dms.Application.Utilities;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;
using MediatR;

namespace dms.Application.UseCases.Documents.Queries.GetDocumentById
{
    public class GetDocumentByIdHandler : IRequestHandler<GetDocumentByIdQuery, DocumentDTO>
    {
        private readonly IDocumentRepository _documentRepository;

        public GetDocumentByIdHandler(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public async Task<DocumentDTO> Handle(GetDocumentByIdQuery request, CancellationToken cancellationToken)
        {
            var document = await _documentRepository.GetByIdAsync(request.DocumentId, cancellationToken);
            if (document is null)
                throw new DomainException(DocumentErrors.NotFound(request.DocumentId));
            return document;
        }
    }
}
