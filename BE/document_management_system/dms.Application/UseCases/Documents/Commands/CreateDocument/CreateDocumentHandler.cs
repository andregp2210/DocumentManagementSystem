using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dms.Application.Contracts.Persistence;
using dms.Application.Contracts.Repositories;
using dms.Domain.Aggregates;
using dms.Domain.ValueObjects;
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.CreateDocument
{
    public class CreateDocumentHandler : IRequestHandler<CreateDocumentCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDocumentRepository _documentRepository;
        private readonly ITagRepository _tagRepository;
        private readonly IDocumentShareRepository _documentShareRepository;

        public CreateDocumentHandler(IUnitOfWork unitOfWork, IDocumentRepository documentRepository, ITagRepository tagRepository, IDocumentShareRepository documentShareRepository)
        {
            _unitOfWork = unitOfWork;
            _documentRepository = documentRepository;
            _tagRepository = tagRepository;
            _documentShareRepository = documentShareRepository;
        }

        public async Task<Guid> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var fileInformation = new FileInformation(
                    request.FileSizeBytes,
                    request.ContentType,
                    request.FileName
                );

                var document = new Document(
                    request.Title,
                    request.Description,
                    fileInformation,
                    request.DocumentAccessType,
                    request.OwnerId,
                    request.FileContent
                );

                var tagsList = new List<Tag>();
                foreach (var value in request.Tags)
                {
                    var newTag = await _tagRepository.FindOrCreateAsync(new Tag(value));
                    tagsList.Add(newTag);
                }

                document.AddTags(tagsList);

                foreach (var sharedWith in request.SharesWith)
                {
                    document.ShareWith(sharedWith.UserId, sharedWith.Permission);
                }

                await _documentRepository.CreateAsync(document);
                await _unitOfWork.CommitTransactionAsync();
                return document.Id;
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;

            }
        }
    }
}
