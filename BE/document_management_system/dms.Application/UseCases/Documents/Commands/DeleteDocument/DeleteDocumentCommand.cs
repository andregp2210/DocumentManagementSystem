using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.DeleteDocument
{
    public class DeleteDocumentCommand : IRequest<Unit>
    {
        public Guid DocumentId { get; set; }
    }
}
