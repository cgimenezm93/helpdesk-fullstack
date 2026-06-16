namespace Helpdesk.Domain.Exceptions;

/// <summary>Violacion de una invariante o regla del dominio. Se traduce a HTTP 409.</summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}
