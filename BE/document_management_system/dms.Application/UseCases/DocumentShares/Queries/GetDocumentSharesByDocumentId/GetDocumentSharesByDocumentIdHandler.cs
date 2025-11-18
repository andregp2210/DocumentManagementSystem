using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using MediatR;

namespace dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId
{
    public class GetDocumentSharesByDocumentIdHandler : IRequestHandler<GetDocumentSharesByDocumentIdQuery, List<DocumentShareDTO>>
    {
        private readonly IDocumentShareRepository _documentShareRepository;

        public GetDocumentSharesByDocumentIdHandler(IDocumentShareRepository documentShareRepository)
        {
            _documentShareRepository = documentShareRepository;
        }

        public async Task<List<DocumentShareDTO>> Handle(GetDocumentSharesByDocumentIdQuery request, CancellationToken cancellationToken)
        {
            var shares = await _documentShareRepository.GetByDocumentIdAsync(request.DocumentId, cancellationToken);
            return shares.Select(s => s.ToDTO()).ToList();
        }
    }
}
