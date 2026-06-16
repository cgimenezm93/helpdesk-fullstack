using Helpdesk.Application.Abstractions;
using Helpdesk.Application.Tickets.Queries;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Tests.Fakes;

internal sealed class FakeTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _store = new();

    public Task<Ticket?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => Task.FromResult(_store.FirstOrDefault(t => t.Id == id));

    public Task<(IReadOnlyList<Ticket> Items, int Total)> QueryAsync(TicketQuery query, CancellationToken ct = default)
    {
        IEnumerable<Ticket> q = _store;
        if (query.Status.HasValue) q = q.Where(t => t.Status == query.Status);
        if (query.Priority.HasValue) q = q.Where(t => t.Priority == query.Priority);
        if (!string.IsNullOrWhiteSpace(query.Q))
        {
            var term = query.Q.ToLower();
            q = q.Where(t => t.Title.ToLower().Contains(term) || t.Description.ToLower().Contains(term));
        }
        var list = q.ToList();
        var page = list.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToList();
        return Task.FromResult(((IReadOnlyList<Ticket>)page, list.Count));
    }

    public Task AddAsync(Ticket ticket, CancellationToken ct = default) { _store.Add(ticket); return Task.CompletedTask; }
    public Task SaveChangesAsync(CancellationToken ct = default) => Task.CompletedTask;
}

internal sealed class FakeCurrentUser : ICurrentUser
{
    public string UserId { get; init; } = "tester@empresa.cl";
}
