using Helpdesk.Application.Tickets.Dtos;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Tickets.Mapping;

internal static class TicketMapper
{
    public static CommentDto ToDto(this Comment c) =>
        new(c.Id, c.TicketId, c.Text, c.CreatedAt, c.CreatedBy);

    public static TicketListItemDto ToListItem(this Ticket t) =>
        new(t.Id, t.Title, t.Priority, t.Status, t.CreatedAt, t.CreatedBy, t.Comments.Count);

    public static TicketDetailDto ToDetail(this Ticket t) =>
        new(t.Id, t.Title, t.Description, t.Priority, t.Status, t.CreatedAt, t.UpdatedAt, t.CreatedBy,
            t.Comments.OrderBy(c => c.CreatedAt).Select(c => c.ToDto()).ToList());
}
