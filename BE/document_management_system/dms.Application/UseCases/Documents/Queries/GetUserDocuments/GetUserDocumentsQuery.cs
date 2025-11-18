using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;
using MediatR;

namespace dms.Application.UseCases.Documents.Queries.GetUserDocuments
{
    public class GetUserDocumentsQuery : IRequest<List<DocumentDTO>>
    {
        public Guid UserId { get; set; }
    }
}
