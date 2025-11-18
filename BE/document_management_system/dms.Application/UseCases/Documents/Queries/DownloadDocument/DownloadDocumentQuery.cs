using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace dms.Application.UseCases.Documents.Queries.DownloadDocument
{
    public class DownloadDocumentQuery : IRequest<DownloadDocumentDTO>
    {
        public Guid DocumentId { get; set; }
    }
}
