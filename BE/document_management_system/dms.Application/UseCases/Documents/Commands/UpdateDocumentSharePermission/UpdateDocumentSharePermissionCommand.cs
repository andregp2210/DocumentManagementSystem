using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Contracts.Enums;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.UpdateDocumentSharePermission
{
    public class UpdateDocumentSharePermissionCommand : IRequest<Unit>
    {
        public Guid DocumentId { get; set; }
        public Guid SharedWithUserId { get; set; }
        public Permission Permission { get; set; }
    }
}
