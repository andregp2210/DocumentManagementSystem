using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using dms.Application.UseCases.Documents.Queries.GetUserDocuments;
using dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId;
using dms.Domain.Aggregates;

namespace dms.Persistence.Utilitites.Projections
{
    public static class DocumentProjections
    {
        public static Expression<Func<Document, DocumentDTO>> ToDocumentDTOLight()
        {
            return d => new DocumentDTO
            {
                Id = d.Id,
                Title = d.Title,
                Description = d.Description,
                FileName = d.FileName,
                FileSizeBytes = d.FileInformation.FileSizeBytes,
                ContentType = d.ContentType,
                DocumentAccessType = d.DocumentAccessType,
                CreatedAt = d.CreatedAt,
                OwnerId = d.OwnerId,
                UpdatedAt = d.UpdatedAt,
                Tags = d.Tags.Select(t => t.Value).ToList(),
                Shares = d.Shares.Select(x =>
                new DocumentShareDTO
                {
                    Id = x.Id,
                    UserId = x.SharedWithUserId,
                    Permission = x.Permission
                }).ToList()
            };
        }
    }
}
