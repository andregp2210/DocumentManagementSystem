using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Contracts.DTOs;
using dms.Contracts.Enums;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.ShareDocument
{
    public class ShareDocumentCommand : IRequest<Unit>
    {
        public Guid DocumentId { get; set; }
        public List<ShareDocumentDto> SharesWith { get; set; } = new List<ShareDocumentDto>();
    }
}
