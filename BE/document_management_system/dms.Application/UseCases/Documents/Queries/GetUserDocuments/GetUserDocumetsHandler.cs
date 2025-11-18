using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Persistence;
using dms.Application.Contracts.Repositories;
using dms.Domain.Aggregates;
using MediatR;

namespace dms.Application.UseCases.Documents.Queries.GetUserDocuments
{
    public class GetUserDocumetsHandler : IRequestHandler<GetUserDocumentsQuery, List<DocumentDTO>>
    {
        private readonly IDocumentRepository _documentRepository;

        public GetUserDocumetsHandler(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }
        public async Task<List<DocumentDTO>> Handle(GetUserDocumentsQuery request, CancellationToken cancellationToken)
        {
            var documents = await _documentRepository.GetByOwnerIdAsync(request.UserId);

            return documents.ToList();
        }
    }
}
