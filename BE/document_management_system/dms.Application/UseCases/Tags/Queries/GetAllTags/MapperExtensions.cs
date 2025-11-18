using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Domain.Aggregates;

namespace dms.Application.UseCases.Tags.Queries.GetAllTags
{
    public static class MapperExtensions
    {
        public static TagDTO ToDTO(this Tag tag)
        {
            var dto = new TagDTO
            {
                Id = tag.Id,
                Value = tag.Value,
                CreatedAt = tag.CreatedAt
            };
            return dto;
        }
    }
}
