namespace TagRefiner.Application.Common.Abstractions.Services;

/// <summary>
/// Provides the authenticated user's identity within the current request scope.
/// Implemented by Infrastructure (reads the JWT principal from HttpContext).
/// </summary>
public interface ICurrentUser
{
    Guid UserId { get; }
}
