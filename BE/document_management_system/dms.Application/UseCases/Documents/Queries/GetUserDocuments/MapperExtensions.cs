using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId;
using dms.Domain.Aggregates;

namespace dms.Application.UseCases.Documents.Queries.GetUserDocuments
{
    public static class MapperExtensions
    {
        public static DocumentDTO ToDTO(this Document document)
        {
            var _shares = document.Shares.Select(x =>
                new DocumentShareDTO
                {
                    Id = x.Id,
                    UserId = x.SharedWithUserId,
                    Permission = x.Permission
                }).ToList();

            var dto = new DocumentDTO
            {
                Id = document.Id,
                Title = document.Title,
                Description = document.Description,
                FileName = document.FileName,
                FileSizeBytes = document.FileInformation.FileSizeBytes,
                ContentType = document.ContentType,
                DocumentAccessType = document.DocumentAccessType,
                CreatedAt = document.CreatedAt,
                UpdatedAt = document.UpdatedAt,
                Tags = document.Tags.Select(t => t.Value).ToList(),
                Shares = _shares,
            };
            return dto;
        }
    }
}
