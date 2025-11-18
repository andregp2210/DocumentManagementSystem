using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dms.Application.UseCases.Tags.Queries.GetAllTags
{
    public class TagDTO
    {
        public Guid Id { get; set; }
        public string Value { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
