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
using MediatR;

namespace dms.Application.UseCases.Documents.Commands.ShareDocument
{
    public class ShareDocumentHandler : IRequestHandler<ShareDocumentCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDocumentRepository _documentRepository;
        private readonly IDocumentShareRepository _documentShareRepository;

        public ShareDocumentHandler(IUnitOfWork unitOfWork, IDocumentRepository documentRepository, IDocumentShareRepository documentShareRepository)
        {
            _unitOfWork = unitOfWork;
            _documentRepository = documentRepository;
            _documentShareRepository = documentShareRepository;
        }
        public async Task<Unit> Handle(ShareDocumentCommand request, CancellationToken cancellationToken)
        {
            var document = await _documentRepository.GetByIdOrThrowAsync(request.DocumentId, cancellationToken);

            var documentShares = await _documentShareRepository.GetByDocumentIdAsync(request.DocumentId, cancellationToken);

            var requestUserIds = request.SharesWith.Select(x => x.UserId).ToHashSet();

            var sharesToCreate = new List<DocumentShare>();
            var sharesToUpdate = new List<DocumentShare>();

            foreach (var item in request.SharesWith)
            {
                var existingShare = documentShares.FirstOrDefault(x => x.SharedWithUserId == item.UserId);

                if (existingShare is null)
                {
                    document.ShareWith(item.UserId, item.Permission);
                    sharesToCreate.Add(document.Shares.FirstOrDefault(x => x.SharedWithUserId == item.UserId)!);
                }
                else
                {
                    existingShare.ChangePermission(item.Permission);
                    sharesToUpdate.Add(existingShare);
                }
            }

            var sharesToDelete = document.Shares
                .Where(x => !requestUserIds.Contains(x.SharedWithUserId))
                .ToList();

            if (sharesToDelete.Any())
            {
                foreach (var share in sharesToDelete)
                {
                    await _documentShareRepository.DeleteAsync(share.Id, cancellationToken);
                }
            }

            if (sharesToCreate.Any())
            {
                await _documentShareRepository.CreateAllAsync(sharesToCreate, cancellationToken);
            }

            if (sharesToUpdate.Any())
            {
                await _documentShareRepository.UpdateAllAsync(sharesToUpdate, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync();
            return Unit.Value;
        }
    }
}
