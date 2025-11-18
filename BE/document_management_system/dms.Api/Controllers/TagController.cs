using dms.Api.DTOs.Common;
using dms.Application.UseCases.Tags.Commands.DeleteTag;
using dms.Application.UseCases.Tags.Queries.GetAllTags;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace dms.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TagController : BaseController
    {
        private readonly IMediator _mediator;

        public TagController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        [Authorize]
        [ProducesResponseType(typeof(ApiResponse<List<TagDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetAll()
        {
            var query = new GetAllTagsQuery();
            var result = await _mediator.Send(query);
            return Ok(ApiResponse<List<TagDTO>>.SuccessResponse(result));
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Manager")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteTagCommand { TagId = id };
            await _mediator.Send(command);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Tag deleted successfully"));
        }
    }
}
