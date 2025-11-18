using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using dms.Application.UseCases.Documents.Queries.GetUserDocuments;
using MediatR;

namespace dms.Application.UseCases.Documents.Queries.GetSharedWithMeDocuments
{
    public class GetSharedWithMeDocumentsHandler : IRequestHandler<GetSharedWithMeDocumentsQuery, List<DocumentDTO>>
    {
        private readonly IDocumentRepository _documentRepository;

        public GetSharedWithMeDocumentsHandler(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public async Task<List<DocumentDTO>> Handle(GetSharedWithMeDocumentsQuery request, CancellationToken cancellationToken)
        {
            var documents = await _documentRepository.GetSharedWithUserAsync(request.UserId, cancellationToken);
            return documents.ToList();
        }
    }
}
