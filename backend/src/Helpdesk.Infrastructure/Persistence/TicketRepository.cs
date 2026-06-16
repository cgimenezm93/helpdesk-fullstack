using Helpdesk.Application.Abstractions;
using Helpdesk.Application.Tickets.Queries;
using Helpdesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Persistence;

public sealed class TicketRepository : ITicketRepository
{
    private readonly HelpdeskDbContext _db;

    public TicketRepository(HelpdeskDbContext db) => _db = db;

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        _db.Tickets.Include(t => t.Comments).FirstOrDefaultAsync(t => t.Id == id, ct);

    public async Task<(IReadOnlyList<Ticket> Items, int Total)> QueryAsync(TicketQuery query, CancellationToken ct = default)
    {
        var q = _db.Tickets.Include(t => t.Comments).AsQueryable();

        if (query.Status.HasValue)
            q = q.Where(t => t.Status == query.Status.Value);

        if (query.Priority.HasValue)
            q = q.Where(t => t.Priority == query.Priority.Value);

        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var term = query.Q.Trim().ToLower();
            q = q.Where(t => t.Title.ToLower().Contains(term) || t.Description.ToLower().Contains(term));
        }

        var total = await q.CountAsync(ct);

        var asc = string.Equals(query.SortDir, "asc", StringComparison.OrdinalIgnoreCase);
        q = query.SortBy?.ToLower() switch
        {
            "title"    => asc ? q.OrderBy(t => t.Title)    : q.OrderByDescending(t => t.Title),
            "priority" => asc ? q.OrderBy(t => t.Priority) : q.OrderByDescending(t => t.Priority),
            "status"   => asc ? q.OrderBy(t => t.Status)   : q.OrderByDescending(t => t.Status),
            _          => asc ? q.OrderBy(t => t.CreatedAt): q.OrderByDescending(t => t.CreatedAt),
        };

        var items = await q
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(Ticket ticket, CancellationToken ct = default) =>
        await _db.Tickets.AddAsync(ticket, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
