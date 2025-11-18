using dms.Api.DTOs.Common;
using dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByDocumentId;
using dms.Application.UseCases.DocumentShares.Queries.GetDocumentSharesByUserId;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dms.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class DocumentShareController : BaseController
    {
        private readonly IMediator _mediator;

        public DocumentShareController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("document/{documentId}")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<DocumentShareDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByDocumentId(Guid documentId)
        {
            var query = new GetDocumentSharesByDocumentIdQuery { DocumentId = documentId };
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<List<DocumentShareDTO>>.SuccessResponse(result));
        }

        [HttpGet("user")]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<DocumentShareDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetByUserId()
        {
            var userId = GetCurrentUserId();
            var query = new GetDocumentSharesByUserIdQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<List<DocumentShareDTO>>.SuccessResponse(result));
        }
    }
}
