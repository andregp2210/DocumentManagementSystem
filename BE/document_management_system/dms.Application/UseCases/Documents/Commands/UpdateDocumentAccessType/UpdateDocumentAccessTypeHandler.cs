using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Repositories;
using dms.Application.Utilities;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.UpdateDocumentAccessType
{
    public class UpdateDocumentAccessTypeHandler : IRequestHandler<UpdateDocumentAccessTypeCommand, Unit>
    {
        private readonly IDocumentRepository _documentRepository;

        public UpdateDocumentAccessTypeHandler(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public async Task<Unit> Handle(UpdateDocumentAccessTypeCommand request, CancellationToken cancellationToken)
        {
            var document = await _documentRepository.GetByIdOrThrowAsync(request.DocumentId, cancellationToken);

            document.UpdateDocumentAccessType(request.DocumentAccessType);
            await _documentRepository.UpdateAsync(document, cancellationToken);

            return Unit.Value;
        }
    }
}
