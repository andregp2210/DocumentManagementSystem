using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Persistence;
using dms.Application.Contracts.Repositories;
using dms.Application.Utilities;
using dms.Domain.Aggregates;
using dms.Domain.Exceptions;
using dms.Domain.Exceptions.Errors;
using dms.Domain.ValueObjects;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.UpdateDocument
{
    public class UpdateDocumentHandler : IRequestHandler<UpdateDocumentCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDocumentRepository _documentRepository;
        private readonly ITagRepository _tagRepository;

        public UpdateDocumentHandler(
            IUnitOfWork unitOfWork,
            IDocumentRepository documentRepository,
            ITagRepository tagRepository)
        {
            _unitOfWork = unitOfWork;
            _documentRepository = documentRepository;
            _tagRepository = tagRepository;
        }
        public async Task<Unit> Handle(UpdateDocumentCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var document = await _documentRepository.GetByIdOrThrowAsync(request.DocumentId, cancellationToken);

                if (request.FileContent != null)
                {
                    var newFileInfo = new FileInformation(
                        request.FileSizeBytes!.Value,
                        request.ContentType!,
                        request.FileName!
                    );
                    document.UpdateFile(newFileInfo, request.FileContent);
                }

                document.UpdateMetadata(request.Title, request.Description);
                document.UpdateDocumentAccessType(request.DocumentAccessType);

                //var currentTags = await _tagRepository.(document.Id, cancellationToken);


                await _documentRepository.UpdateAsync(document, cancellationToken);
                await _unitOfWork.CommitTransactionAsync();
                return Unit.Value;
            }
            catch (Exception ex)
            {

                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}
