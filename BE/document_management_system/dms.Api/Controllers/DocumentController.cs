
using System.Security.Claims;
using Azure.Core;
using dms.Api.DTOs.Common;
using dms.Api.DTOs.Documents;
using dms.Application.UseCases.Documents.Commands.CreateDocument;
using dms.Application.UseCases.Documents.Commands.DeleteDocument;
using dms.Application.UseCases.Documents.Commands.RevokeDocumentAccess;
using dms.Application.UseCases.Documents.Commands.ShareDocument;
using dms.Application.UseCases.Documents.Commands.UpdateDocument;
using dms.Application.UseCases.Documents.Commands.UpdateDocumentAccessType;
using dms.Application.UseCases.Documents.Commands.UpdateDocumentSharePermission;
using dms.Application.UseCases.Documents.Queries.DownloadDocument;
using dms.Application.UseCases.Documents.Queries.GetDocumentById;
using dms.Application.UseCases.Documents.Queries.GetPublicDocuments;
using dms.Application.UseCases.Documents.Queries.GetSharedWithMeDocuments;
using dms.Application.UseCases.Documents.Queries.GetUserDocuments;
using dms.Contracts.DTOs;
using dms.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace dms.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DocumentController : BaseController
    {
        private readonly IMediator _mediator;

        public DocumentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        private async Task<byte[]> ConvertToByteArrayAsync(IFormFile file)
        {
            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            return memoryStream.ToArray();
        }

        private static List<T> FromJsonList<T>(string jsonClass)
        {
            if (string.IsNullOrEmpty(jsonClass))
            {
                return new List<T>();
            }

            var settings = new JsonSerializerSettings
            {
                ContractResolver = new DefaultContractResolver
                {
                    NamingStrategy = new CamelCaseNamingStrategy()
                }
            };
            return JsonConvert.DeserializeObject<List<T>>(jsonClass, settings) ?? new List<T>();
        }

        [HttpGet("")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<DocumentDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByUserId()
        {
            var userId = GetCurrentUserId();
            var query = new GetUserDocumentsQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<List<DocumentDTO>>.SuccessResponse(result));
        }

        [HttpGet("{id}/download")]
        [Authorize]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Download(Guid id)
        {
            var query = new DownloadDocumentQuery { DocumentId = id };
            var result = await _mediator.Send(query);
            return File(result.FileContent, result.ContentType, result.FileName);
        }

        [HttpGet("shared-with-me")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<DocumentDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetSharedWithMe()
        {
            var userId = GetCurrentUserId();
            var query = new GetSharedWithMeDocumentsQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<List<DocumentDTO>>.SuccessResponse(result));
        }

        [HttpGet("public")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<DocumentDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetPublic()
        {
            var query = new GetPublicDocumentsQuery();
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<List<DocumentDTO>>.SuccessResponse(result));
        }

        [HttpPost]
        [Authorize]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(ApiResponse<DocumentUploadResponseDTO>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Post([FromForm] CreateDocumentRequest request)
        {

            var userId = GetCurrentUserId();
            var content = await ConvertToByteArrayAsync(request.File);
            var sharesWith = FromJsonList<ShareDocumentDto>(request.SharesWithJson ?? "");
            var command = new CreateDocumentCommand
            {
                Title = request.Title,
                Description = request.Description,
                FileName = request.File.FileName,
                ContentType = request.File.ContentType,
                FileSizeBytes = request.File.Length,
                DocumentAccessType = request.DocumentAccessType,
                OwnerId = userId,
                Tags = request.Tags,
                FileContent = content,
                SharesWith = sharesWith!
            };
            var result = await _mediator.Send(command);
            return CreatedAtAction(
            nameof(GetById),
            new { id = result },
            ApiResponse<DocumentUploadResponseDTO>.SuccessResponse(
                new DocumentUploadResponseDTO { DocumentId = result },
                "Document uploaded successfully"
            )
    );
        }

        [HttpPost("{id}/share")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Share(Guid id, [FromBody] ShareDocumentRequest request)
        {
            var command = new ShareDocumentCommand
            {
                DocumentId = id,
                SharesWith = request.SharesWith
            };

            await _mediator.Send(command);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Document shared successfully"));
        }

        [HttpPut("{id}")]
        [Authorize]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Put(Guid id, [FromForm] UpdateDocumentRequest request)
        {
            byte[]? fileContent = null;
            string? fileName = null;
            string? contentType = null;
            long? fileSizeBytes = null;

            if (request.File != null)
            {
                fileContent = await ConvertToByteArrayAsync(request.File);
                fileName = request.File.FileName;
                contentType = request.File.ContentType;
                fileSizeBytes = request.File.Length;
            }

            var sharesWith = FromJsonList<ShareDocumentDto>(request.SharesWithJson ?? "");

            var command = new UpdateDocumentCommand
            {
                DocumentId = id,
                Title = request.Title,
                Description = request.Description,
                Tags = request.Tags,
                DocumentAccessType = request.DocumentAccessType,
                SharesWith = sharesWith!,
                FileContent = fileContent,
                FileName = fileName,
                ContentType = contentType,
                FileSizeBytes = fileSizeBytes
            };

            await _mediator.Send(command);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Document updated successfully"));
        }





        [HttpPut("{id}/update/{userId}/permission")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeSharePermission(Guid id, Guid userId, [FromBody] UpdatePermissionRequest request)
        {
            var command = new UpdateDocumentSharePermissionCommand
            {
                DocumentId = id,
                SharedWithUserId = userId,
                Permission = request.Permission
            };

            await _mediator.Send(command);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Permission updated successfully"));
        }

        [HttpDelete("{id}/share/{userId}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RevokeAccess(Guid id, Guid userId)
        {
            var command = new RevokeDocumentAccessCommand
            {
                DocumentId = id,
                SharedWithUserId = userId
            };

            await _mediator.Send(command);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Access revoked successfully"));
        }

        [HttpDelete("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteDocumentCommand { DocumentId = id };
            await _mediator.Send(command);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Document deleted successfully"));
        }

        [HttpPatch("{id}/access-type")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateAccessType(Guid id, [FromBody] UpdateDocumentAccessTypeRequest request)
        {
            var command = new UpdateDocumentAccessTypeCommand
            {
                DocumentId = id,
                DocumentAccessType = request.DocumentAccessType
            };

            await _mediator.Send(command);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Access type updated successfully"));
        }
        [HttpGet("{id}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<DocumentDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetDocumentByIdQuery { DocumentId = id };
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<DocumentDTO>.SuccessResponse(result));
        }
    }
}
