using FluentValidation;
using Helpdesk.Application.Abstractions;
using Helpdesk.Application.Common;
using Helpdesk.Application.Tickets.Dtos;
using Helpdesk.Application.Tickets.Mapping;
using Helpdesk.Application.Tickets.Queries;
using Helpdesk.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Helpdesk.Application.Tickets.Services;

public sealed class TicketService : ITicketService
{
    private readonly ITicketRepository _repo;
    private readonly ICurrentUser _user;
    private readonly ILogger<TicketService> _logger;
    private readonly IValidator<CreateTicketRequest> _createValidator;
    private readonly IValidator<UpdateTicketRequest> _updateValidator;
    private readonly IValidator<ChangeStatusRequest> _statusValidator;
    private readonly IValidator<CreateCommentRequest> _commentValidator;

    public TicketService(
        ITicketRepository repo,
        ICurrentUser user,
        ILogger<TicketService> logger,
        IValidator<CreateTicketRequest> createValidator,
        IValidator<UpdateTicketRequest> updateValidator,
        IValidator<ChangeStatusRequest> statusValidator,
        IValidator<CreateCommentRequest> commentValidator)
    {
        _repo = repo;
        _user = user;
        _logger = logger;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _statusValidator = statusValidator;
        _commentValidator = commentValidator;
    }

    public async Task<PagedResult<TicketListItemDto>> QueryAsync(TicketQuery query, CancellationToken ct = default)
    {
        query.Page = query.Page < 1 ? 1 : query.Page;
        query.PageSize = Math.Clamp(query.PageSize, 1, 100);

        var (items, total) = await _repo.QueryAsync(query, ct);
        var dtos = items.Select(t => t.ToListItem()).ToList();
        return new PagedResult<TicketListItemDto>(dtos, query.Page, query.PageSize, total);
    }

    public async Task<TicketDetailDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var ticket = await _repo.GetByIdAsync(id, ct) ?? throw new NotFoundException("Ticket", id);
        return ticket.ToDetail();
    }

    public async Task<TicketDetailDto> CreateAsync(CreateTicketRequest request, CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, ct);

        var ticket = new Ticket(request.Title.Trim(), request.Description.Trim(), request.Priority, _user.UserId);
        await _repo.AddAsync(ticket, ct);
        await _repo.SaveChangesAsync(ct);

        _logger.LogInformation("Ticket {TicketId} creado por {User}", ticket.Id, _user.UserId);
        return ticket.ToDetail();
    }

    public async Task<TicketDetailDto> UpdateAsync(Guid id, UpdateTicketRequest request, CancellationToken ct = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, ct);

        var ticket = await _repo.GetByIdAsync(id, ct) ?? throw new NotFoundException("Ticket", id);
        ticket.Update(request.Title.Trim(), request.Description.Trim(), request.Priority);
        await _repo.SaveChangesAsync(ct);

        _logger.LogInformation("Ticket {TicketId} actualizado por {User}", id, _user.UserId);
        return ticket.ToDetail();
    }

    public async Task<TicketDetailDto> ChangeStatusAsync(Guid id, ChangeStatusRequest request, CancellationToken ct = default)
    {
        await _statusValidator.ValidateAndThrowAsync(request, ct);

        var ticket = await _repo.GetByIdAsync(id, ct) ?? throw new NotFoundException("Ticket", id);
        ticket.ChangeStatus(request.Status);
        await _repo.SaveChangesAsync(ct);

        _logger.LogInformation("Ticket {TicketId} -> estado {Status} por {User}", id, request.Status, _user.UserId);
        return ticket.ToDetail();
    }

    public async Task<CommentDto> AddCommentAsync(Guid ticketId, CreateCommentRequest request, CancellationToken ct = default)
    {
        await _commentValidator.ValidateAndThrowAsync(request, ct);

        var ticket = await _repo.GetByIdAsync(ticketId, ct) ?? throw new NotFoundException("Ticket", ticketId);
        var comment = ticket.AddComment(request.Text.Trim(), _user.UserId);
        await _repo.SaveChangesAsync(ct);

        _logger.LogInformation("Comentario {CommentId} agregado a {TicketId} por {User}", comment.Id, ticketId, _user.UserId);
        return comment.ToDto();
    }

    public async Task<IReadOnlyList<CommentDto>> GetCommentsAsync(Guid ticketId, CancellationToken ct = default)
    {
        var ticket = await _repo.GetByIdAsync(ticketId, ct) ?? throw new NotFoundException("Ticket", ticketId);
        return ticket.Comments.OrderBy(c => c.CreatedAt).Select(c => c.ToDto()).ToList();
    }
}
