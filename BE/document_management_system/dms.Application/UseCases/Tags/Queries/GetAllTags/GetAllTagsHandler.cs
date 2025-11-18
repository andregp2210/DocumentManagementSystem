using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using MediatR;

namespace dms.Application.UseCases.Tags.Queries.GetAllTags
{
    public class GetAllTagsHandler : IRequestHandler<GetAllTagsQuery, List<TagDTO>>
    {
        private readonly ITagRepository _tagRepository;

        public GetAllTagsHandler(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<List<TagDTO>> Handle(GetAllTagsQuery request, CancellationToken cancellationToken)
        {
            var tags = await _tagRepository.GetAllAsync(cancellationToken);
            return tags.Select(t => t.ToDTO()).ToList();
        }
    }
}
