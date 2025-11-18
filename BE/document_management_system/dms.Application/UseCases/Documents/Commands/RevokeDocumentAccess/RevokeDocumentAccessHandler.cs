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

namespace dms.Application.UseCases.Documents.Commands.RevokeDocumentAccess
{
    public class RevokeDocumentAccessHandler : IRequestHandler<RevokeDocumentAccessCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDocumentRepository _documentRepository;

        public RevokeDocumentAccessHandler(IUnitOfWork unitOfWork, IDocumentRepository documentRepository)
        {
            _unitOfWork = unitOfWork;
            _documentRepository = documentRepository;
        }

        public async Task<Unit> Handle(RevokeDocumentAccessCommand request, CancellationToken cancellationToken)
        {
            var document = await _documentRepository.GetByIdOrThrowAsync(request.DocumentId, cancellationToken);

            document.RevokeAccess(request.SharedWithUserId);

            await _documentRepository.UpdateAsync(document, cancellationToken);
            await _unitOfWork.SaveChangesAsync();
            return Unit.Value;
        }
    }
}
