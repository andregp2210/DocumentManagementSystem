using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using dms.Application.UseCases.Documents.Queries.GetUserDocuments;
using MediatR;

namespace dms.Application.UseCases.Documents.Queries.GetPublicDocuments
{
    public class GetPublicDocumentsHandler : IRequestHandler<GetPublicDocumentsQuery, List<DocumentDTO>>
    {
        private readonly IDocumentRepository _documentRepository;

        public GetPublicDocumentsHandler(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public async Task<List<DocumentDTO>> Handle(GetPublicDocumentsQuery request, CancellationToken cancellationToken)
        {
            var documents = await _documentRepository.GetPublicDocumentsAsync(cancellationToken);
            return documents.ToList();
        }
    }
}
