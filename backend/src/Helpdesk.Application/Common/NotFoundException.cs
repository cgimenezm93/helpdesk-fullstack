namespace Helpdesk.Application.Common;

/// <summary>Recurso solicitado que no existe. Se traduce a HTTP 404.</summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string entity, object key)
        : base($"{entity} '{key}' no fue encontrado.") { }
}
