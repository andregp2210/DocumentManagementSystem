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

namespace dms.Application.UseCases.Documents.Commands.UpdateDocumentSharePermission
{
    public class UpdateDocumentSharePermissionHandler : IRequestHandler<UpdateDocumentSharePermissionCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDocumentRepository _documentRepository;

        public UpdateDocumentSharePermissionHandler(IUnitOfWork unitOfWork, IDocumentRepository documentRepository)
        {
            _unitOfWork = unitOfWork;
            _documentRepository = documentRepository;
        }
        public async Task<Unit> Handle(UpdateDocumentSharePermissionCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var document = await _documentRepository.GetByIdOrThrowAsync(request.DocumentId, cancellationToken);

                document.ChangeSharePermission(request.SharedWithUserId, request.Permission);

                await _documentRepository.UpdateAsync(document, cancellationToken);
                await _unitOfWork.CommitTransactionAsync();
                return Unit.Value;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}
