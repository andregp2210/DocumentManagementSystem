using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId;
using dms.Contracts.Enums;
using dms.Domain.Aggregates;

namespace dms.Application.UseCases.Documents.Queries.GetUserDocuments
{
    public class DocumentDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string FileName { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public Guid OwnerId { get; set; }
        public string ContentType { get; set; } = string.Empty;
        public DocumentAccessType DocumentAccessType { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<string> Tags { get; set; } = new();
        public List<DocumentShareDTO> Shares { get; set; } = new List<DocumentShareDTO>();
    }

}
