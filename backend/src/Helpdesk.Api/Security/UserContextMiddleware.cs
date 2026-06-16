using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Security;

public sealed class UserContextMiddleware
{
    private readonly RequestDelegate _next;
    public UserContextMiddleware(RequestDelegate next) => _next = next;

    public async Task Invoke(HttpContext ctx)
    {
        var path = ctx.Request.Path.Value ?? string.Empty;

        if (!path.StartsWith("/api", StringComparison.OrdinalIgnoreCase))
        {
            await _next(ctx);
            return;
        }

        var user = ctx.Request.Headers["X-User"].ToString();
        if (string.IsNullOrWhiteSpace(user))
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            ctx.Response.ContentType = "application/problem+json";
            await ctx.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "No autenticado",
                Detail = "Falta el header 'X-User'."
            });
            return;
        }

        await _next(ctx);
    }
}
