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

namespace dms.Application.UseCases.Documents.Queries.DownloadDocument
{
    public class DownloadDocumentHandler : IRequestHandler<DownloadDocumentQuery, DownloadDocumentDTO>
    {
        private readonly IDocumentRepository _documentRepository;

        public DownloadDocumentHandler(IDocumentRepository documentRepository)
        {
            _documentRepository = documentRepository;
        }

        public async Task<DownloadDocumentDTO> Handle(DownloadDocumentQuery request, CancellationToken cancellationToken)
        {
            var document = await _documentRepository.GetByIdOrThrowAsync(request.DocumentId, cancellationToken);

            return new DownloadDocumentDTO
            {
                FileContent = document.FileContent,
                FileName = document.FileName,
                ContentType = document.ContentType
            };
        }
    }
}
