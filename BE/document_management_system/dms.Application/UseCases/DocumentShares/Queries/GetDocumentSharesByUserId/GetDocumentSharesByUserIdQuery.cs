using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId;
using MediatR;

namespace dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByUserId
{
    public class GetDocumentSharesByUserIdQuery : IRequest<List<DocumentShareDTO>>
    {
        public Guid UserId { get; set; }
    }
}
