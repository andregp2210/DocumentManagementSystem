using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Persistence;
using dms.Application.Contracts.Repositories;
using dms.Application.Utilities;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.DeleteDocument
{
    public class DeleteDocumentHandler : IRequestHandler<DeleteDocumentCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDocumentRepository _documentRepository;

        public DeleteDocumentHandler(IUnitOfWork unitOfWork, IDocumentRepository documentRepository)
        {
            _unitOfWork = unitOfWork;
            _documentRepository = documentRepository;
        }
        public async Task<Unit> Handle(DeleteDocumentCommand request, CancellationToken cancellationToken)
        {
            var document = await _documentRepository.GetByIdOrThrowAsync(request.DocumentId, cancellationToken);

            await _documentRepository.DeleteAsync(request.DocumentId, cancellationToken);
            await _unitOfWork.SaveChangesAsync();
            return Unit.Value;
        }
    }
}
