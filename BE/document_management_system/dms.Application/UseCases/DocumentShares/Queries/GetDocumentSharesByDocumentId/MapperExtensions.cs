using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;

namespace dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId
{
    public static class MapperExtensions
    {
        public static DocumentShareDTO ToDTO(this DocumentShare documentShare)
        {
            var dto = new DocumentShareDTO
            {
                Id = documentShare.Id,
                UserId = documentShare.SharedWithUserId,
                Permission = documentShare.Permission,
            };

            return dto;
        }
    }
}
