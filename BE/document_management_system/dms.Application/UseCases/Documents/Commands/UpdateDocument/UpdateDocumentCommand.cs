using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Contracts.DTOs;
using dms.Contracts.Enums;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.UpdateDocument
{
    public class UpdateDocumentCommand : IRequest<Unit>
    {
        public Guid DocumentId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<string> Tags { get; set; } = new();
        public DocumentAccessType DocumentAccessType { get; set; }
        public List<ShareDocumentDto> SharesWith { get; set; } = new();
        public byte[]? FileContent { get; set; }
        public string? FileName { get; set; }
        public string? ContentType { get; set; }
        public long? FileSizeBytes { get; set; }
    }
}
