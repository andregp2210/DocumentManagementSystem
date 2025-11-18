using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Contracts.Enums;
using dms.Contracts.DTOs;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.CreateDocument
{
   
    public class CreateDocumentCommand : IRequest<Guid>
    {
        public Guid OwnerId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = new List<string>();
        public DocumentAccessType DocumentAccessType { get; set; }
        public byte[] FileContent { get; set; } = Array.Empty<byte>();
        public List<ShareDocumentDto> SharesWith { get; set; } = new List<ShareDocumentDto>();
    }

    
}
