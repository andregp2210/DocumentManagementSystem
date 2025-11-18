using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.RevokeDocumentAccess
{
    public class RevokeDocumentAccessCommand : IRequest<Unit>
    {
        public Guid DocumentId { get; set; }
        public Guid SharedWithUserId { get; set; }
    }
}
