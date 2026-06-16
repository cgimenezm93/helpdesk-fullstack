namespace Helpdesk.Domain.Entities;

public sealed class Comment
{
    public Guid Id { get; private set; }
    public Guid TicketId { get; private set; }
    public string Text { get; private set; } = default!;
    public DateTime CreatedAt { get; private set; }
    public string CreatedBy { get; private set; } = default!;

    private Comment() { } // EF Core

    internal Comment(Guid ticketId, string text, string createdBy)
    {
        Id = Guid.NewGuid();
        TicketId = ticketId;
        Text = text;
        CreatedAt = DateTime.UtcNow;
        CreatedBy = createdBy;
    }
}
