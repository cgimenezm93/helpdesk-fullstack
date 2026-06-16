using Helpdesk.Application.Abstractions;

namespace Helpdesk.Api.Security;

public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _accessor;
    public CurrentUser(IHttpContextAccessor accessor) => _accessor = accessor;

    public string UserId =>
        _accessor.HttpContext?.Request.Headers["X-User"].ToString() is { Length: > 0 } u ? u : "system";
}
