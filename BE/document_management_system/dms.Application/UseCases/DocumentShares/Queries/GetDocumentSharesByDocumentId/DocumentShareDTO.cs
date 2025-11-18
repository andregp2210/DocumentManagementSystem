using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Contracts.Enums;

namespace dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId
{
    public class DocumentShareDTO
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public Permission Permission { get; set; }
    }
}
