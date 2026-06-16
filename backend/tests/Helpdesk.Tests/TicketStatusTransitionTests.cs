using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Enums;
using Helpdesk.Domain.Exceptions;
using Xunit;

namespace Helpdesk.Tests;

public class TicketStatusTransitionTests
{
    private static Ticket NewTicket() =>
        new("Titulo valido", "Descripcion suficientemente larga.", TicketPriority.Medium, "x@y.cl");

    [Fact]
    public void NewTicket_StartsOpen()
    {
        Assert.Equal(TicketStatus.Open, NewTicket().Status);
    }

    [Fact]
    public void Open_To_InProgress_IsAllowed()
    {
        var t = NewTicket();
        t.ChangeStatus(TicketStatus.InProgress);
        Assert.Equal(TicketStatus.InProgress, t.Status);
    }

    [Fact]
    public void FullHappyPath_Open_InProgress_Resolved_Closed()
    {
        var t = NewTicket();
        t.ChangeStatus(TicketStatus.InProgress);
        t.ChangeStatus(TicketStatus.Resolved);
        t.ChangeStatus(TicketStatus.Closed);
        Assert.Equal(TicketStatus.Closed, t.Status);
    }

    [Fact]
    public void Open_To_Closed_Throws()
    {
        var t = NewTicket();
        Assert.Throws<InvalidStatusTransitionException>(() => t.ChangeStatus(TicketStatus.Closed));
    }

    [Fact]
    public void Closed_IsTerminal()
    {
        var t = NewTicket();
        t.ChangeStatus(TicketStatus.InProgress);
        t.ChangeStatus(TicketStatus.Resolved);
        t.ChangeStatus(TicketStatus.Closed);
        Assert.Throws<InvalidStatusTransitionException>(() => t.ChangeStatus(TicketStatus.InProgress));
    }

    [Fact]
    public void SameStatus_Throws()
    {
        var t = NewTicket();
        Assert.Throws<InvalidStatusTransitionException>(() => t.ChangeStatus(TicketStatus.Open));
    }
}
