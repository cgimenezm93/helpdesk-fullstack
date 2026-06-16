using FluentValidation;
using Helpdesk.Application.Common;
using Helpdesk.Application.Tickets.Dtos;
using Helpdesk.Application.Tickets.Queries;
using Helpdesk.Application.Tickets.Services;
using Helpdesk.Application.Tickets.Validation;
using Helpdesk.Domain.Enums;
using Helpdesk.Tests.Fakes;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace Helpdesk.Tests;

public class TicketServiceTests
{
    private static TicketService BuildSut(FakeTicketRepository repo) =>
        new(
            repo,
            new FakeCurrentUser(),
            NullLogger<TicketService>.Instance,
            new CreateTicketRequestValidator(),
            new UpdateTicketRequestValidator(),
            new ChangeStatusRequestValidator(),
            new CreateCommentRequestValidator());

    [Fact]
    public async Task Create_SetsOpenStatus_And_CreatedByCurrentUser()
    {
        var sut = BuildSut(new FakeTicketRepository());
        var dto = await sut.CreateAsync(new CreateTicketRequest("Titulo valido", "Descripcion larga ok.", TicketPriority.High));

        Assert.Equal(TicketStatus.Open, dto.Status);
        Assert.Equal("tester@empresa.cl", dto.CreatedBy);
        Assert.NotEqual(Guid.Empty, dto.Id);
    }

    [Fact]
    public async Task Create_WithShortTitle_ThrowsValidation()
    {
        var sut = BuildSut(new FakeTicketRepository());
        await Assert.ThrowsAsync<ValidationException>(() =>
            sut.CreateAsync(new CreateTicketRequest("ab", "Descripcion larga ok.", TicketPriority.Low)));
    }

    [Fact]
    public async Task GetById_NotFound_Throws()
    {
        var sut = BuildSut(new FakeTicketRepository());
        await Assert.ThrowsAsync<NotFoundException>(() => sut.GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task AddComment_ToMissingTicket_Throws()
    {
        var sut = BuildSut(new FakeTicketRepository());
        await Assert.ThrowsAsync<NotFoundException>(() =>
            sut.AddCommentAsync(Guid.NewGuid(), new CreateCommentRequest("Hola")));
    }

    [Fact]
    public async Task ChangeStatus_InvalidTransition_Throws()
    {
        var repo = new FakeTicketRepository();
        var sut = BuildSut(repo);
        var created = await sut.CreateAsync(new CreateTicketRequest("Titulo valido", "Descripcion larga ok.", TicketPriority.Low));

        await Assert.ThrowsAsync<Helpdesk.Domain.Exceptions.InvalidStatusTransitionException>(() =>
            sut.ChangeStatusAsync(created.Id, new ChangeStatusRequest(TicketStatus.Closed)));
    }
}
