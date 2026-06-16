using Helpdesk.Domain.Enums;
using Helpdesk.Domain.Exceptions;

namespace Helpdesk.Domain.Entities;

/// <summary>
/// Aggregate root. Encapsula sus invariantes: el estado solo cambia a traves de
/// ChangeStatus y los comentarios solo se crean via AddComment.
/// </summary>
public sealed class Ticket
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = default!;
    public string Description { get; private set; } = default!;
    public TicketPriority Priority { get; private set; }
    public TicketStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public string CreatedBy { get; private set; } = default!;

    private readonly List<Comment> _comments = new();
    public IReadOnlyCollection<Comment> Comments => _comments.AsReadOnly();

    private static readonly IReadOnlyDictionary<TicketStatus, TicketStatus[]> AllowedTransitions =
        new Dictionary<TicketStatus, TicketStatus[]>
        {
            [TicketStatus.Open]       = new[] { TicketStatus.InProgress },
            [TicketStatus.InProgress] = new[] { TicketStatus.Resolved, TicketStatus.Open },
            [TicketStatus.Resolved]   = new[] { TicketStatus.Closed, TicketStatus.InProgress },
            [TicketStatus.Closed]     = Array.Empty<TicketStatus>()
        };

    private Ticket() { } // EF Core

    public Ticket(string title, string description, TicketPriority priority, string createdBy)
    {
        Id = Guid.NewGuid();
        Title = title;
        Description = description;
        Priority = priority;
        Status = TicketStatus.Open;
        CreatedAt = DateTime.UtcNow;
        CreatedBy = createdBy;
    }

    public void Update(string title, string description, TicketPriority priority)
    {
        Title = title;
        Description = description;
        Priority = priority;
        Touch();
    }

    public void ChangeStatus(TicketStatus next)
    {
        if (next == Status || !AllowedTransitions[Status].Contains(next))
            throw new InvalidStatusTransitionException(Status, next);

        Status = next;
        Touch();
    }

    public Comment AddComment(string text, string createdBy)
    {
        var comment = new Comment(Id, text, createdBy);
        _comments.Add(comment);
        Touch();
        return comment;
    }

    private void Touch() => UpdatedAt = DateTime.UtcNow;
}
