using Helpdesk.Application.Tickets.Dtos;
using Helpdesk.Application.Tickets.Services;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:guid}/comments")]
[Produces("application/json")]
public sealed class CommentsController : ControllerBase
{
    private readonly ITicketService _service;
    public CommentsController(ITicketService service) => _service = service;

    /// <summary>Lista los comentarios de un ticket.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CommentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CommentDto>>> List(Guid ticketId, CancellationToken ct)
        => Ok(await _service.GetCommentsAsync(ticketId, ct));

    /// <summary>Agrega un comentario a un ticket.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(CommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CommentDto>> Create(Guid ticketId, [FromBody] CreateCommentRequest request, CancellationToken ct)
    {
        var created = await _service.AddCommentAsync(ticketId, request, ct);
        return CreatedAtAction(nameof(List), new { ticketId }, created);
    }
}
