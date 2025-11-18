using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.UseCases.Documents.Queries.GetUserDocuments;
using MediatR;

namespace dms.Application.UseCases.Documents.Queries.GetDocumentById
{
    public class GetDocumentByIdQuery : IRequest<DocumentDTO>
    {
        public Guid DocumentId { get; set; }
    }
}
