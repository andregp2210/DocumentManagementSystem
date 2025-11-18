using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId
{
    public class GetDocumentSharesByDocumentIdQuery : IRequest<List<DocumentShareDTO>>
    {
        public Guid DocumentId { get; set; }
    }
}
