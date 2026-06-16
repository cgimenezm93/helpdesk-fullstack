using FluentValidation;
using Helpdesk.Application.Common;
using Helpdesk.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext ctx)
    {
        try
        {
            await _next(ctx);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            await WriteProblem(ctx, StatusCodes.Status400BadRequest, "Error de validacion",
                "Uno o mas campos son invalidos.", extensions: new() { ["errors"] = errors });
        }
        catch (NotFoundException ex)
        {
            await WriteProblem(ctx, StatusCodes.Status404NotFound, "No encontrado", ex.Message);
        }
        catch (DomainException ex)
        {
            await WriteProblem(ctx, StatusCodes.Status409Conflict, "Conflicto", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado en {Path}", ctx.Request.Path);
            await WriteProblem(ctx, StatusCodes.Status500InternalServerError, "Error interno",
                "Ocurrio un error inesperado.");
        }
    }

    private static async Task WriteProblem(HttpContext ctx, int status, string title, string detail,
        Dictionary<string, object?>? extensions = null)
    {
        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = ctx.Request.Path
        };
        if (extensions is not null)
            foreach (var kv in extensions) problem.Extensions[kv.Key] = kv.Value;

        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/problem+json";
        await ctx.Response.WriteAsJsonAsync(problem);
    }
}
