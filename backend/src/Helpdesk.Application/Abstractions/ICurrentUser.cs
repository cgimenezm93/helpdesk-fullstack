namespace Helpdesk.Application.Abstractions;

/// <summary>Puerto para obtener el usuario actual. La implementacion vive en la capa Api.</summary>
public interface ICurrentUser
{
    string UserId { get; }
}
