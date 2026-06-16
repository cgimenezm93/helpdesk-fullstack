using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.Tickets.Queries;

public sealed class TicketQuery
{
    public TicketStatus? Status { get; set; }
    public TicketPriority? Priority { get; set; }
    public string? Q { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? SortBy { get; set; } = "createdAt";
    public string? SortDir { get; set; } = "desc";
}
