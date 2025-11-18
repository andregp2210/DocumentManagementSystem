using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Contracts.Enums;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.UpdateDocumentAccessType
{
    public class UpdateDocumentAccessTypeCommand : IRequest<Unit>
    {
        public Guid DocumentId { get; set; }
        public DocumentAccessType DocumentAccessType { get; set; }
    }
}
