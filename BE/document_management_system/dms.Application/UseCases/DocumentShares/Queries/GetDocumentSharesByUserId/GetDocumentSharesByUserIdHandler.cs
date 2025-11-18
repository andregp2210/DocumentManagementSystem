using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId;
using MediatR;

namespace dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByUserId
{
    public class GetDocumentSharesByUserIdHandler : IRequestHandler<GetDocumentSharesByUserIdQuery, List<DocumentShareDTO>>
    {
        private readonly IDocumentShareRepository _documentShareRepository;

        public GetDocumentSharesByUserIdHandler(IDocumentShareRepository documentShareRepository)
        {
            _documentShareRepository = documentShareRepository;
        }

        public async Task<List<DocumentShareDTO>> Handle(GetDocumentSharesByUserIdQuery request, CancellationToken cancellationToken)
        {
            var shares = await _documentShareRepository.GetBySharedWithUserIdAsync(request.UserId, cancellationToken);
            return shares.Select(s => s.ToDTO()).ToList();
        }
    }
}
