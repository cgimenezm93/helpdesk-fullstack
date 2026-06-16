using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.Tickets.Dtos;

public sealed record CreateTicketRequest(string Title, string Description, TicketPriority Priority);
public sealed record UpdateTicketRequest(string Title, string Description, TicketPriority Priority);
public sealed record ChangeStatusRequest(TicketStatus Status);
public sealed record CreateCommentRequest(string Text);

public sealed record CommentDto(Guid Id, Guid TicketId, string Text, DateTime CreatedAt, string CreatedBy);

public sealed record TicketListItemDto(
    Guid Id, string Title, TicketPriority Priority, TicketStatus Status,
    DateTime CreatedAt, string CreatedBy, int CommentsCount);

public sealed record TicketDetailDto(
    Guid Id, string Title, string Description, TicketPriority Priority, TicketStatus Status,
    DateTime CreatedAt, DateTime? UpdatedAt, string CreatedBy, IReadOnlyList<CommentDto> Comments);
