using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace dms.Application.UseCases.Tags.Queries.GetAllTags
{
    public class GetAllTagsQuery : IRequest<List<TagDTO>>
    {
    }
}
