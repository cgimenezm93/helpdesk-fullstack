using Helpdesk.Application.Common;
using Helpdesk.Application.Tickets.Dtos;
using Helpdesk.Application.Tickets.Queries;

namespace Helpdesk.Application.Tickets.Services;

public interface ITicketService
{
    Task<PagedResult<TicketListItemDto>> QueryAsync(TicketQuery query, CancellationToken ct = default);
    Task<TicketDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<TicketDetailDto> CreateAsync(CreateTicketRequest request, CancellationToken ct = default);
    Task<TicketDetailDto> UpdateAsync(Guid id, UpdateTicketRequest request, CancellationToken ct = default);
    Task<TicketDetailDto> ChangeStatusAsync(Guid id, ChangeStatusRequest request, CancellationToken ct = default);
    Task<CommentDto> AddCommentAsync(Guid ticketId, CreateCommentRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CommentDto>> GetCommentsAsync(Guid ticketId, CancellationToken ct = default);
}
