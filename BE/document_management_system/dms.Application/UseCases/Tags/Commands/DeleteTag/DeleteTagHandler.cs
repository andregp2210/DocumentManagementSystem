using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Persistence;
using dms.Application.Contracts.Repositories;
using MediatR;

namespace dms.Application.UseCases.Tags.Commands.DeleteTag
{
    public class DeleteTagHandler : IRequestHandler<DeleteTagCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITagRepository _tagRepository;

        public DeleteTagHandler(IUnitOfWork unitOfWork, ITagRepository tagRepository)
        {
            _unitOfWork = unitOfWork;
            _tagRepository = tagRepository;
        }

        public async Task<Unit> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
        {
            await _tagRepository.DeleteAsync(request.TagId, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
            return Unit.Value;
        }
    }
}
