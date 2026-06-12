namespace TagRefiner.Application.Common.Abstractions.Services;

/// <summary>
/// Issues, refreshes, and revokes JWT access tokens and refresh tokens (rules 3, 4).
/// Implemented by Infrastructure.
/// </summary>
public interface ITokenService
{
    /// <summary>Issues a new access + refresh token pair for the given user.</summary>
    Task<TokenPair> IssueAsync(Guid userId, CancellationToken ct);

    /// <summary>
    /// Validates the refresh token and returns a new access token.
    /// Returns null when the refresh token is invalid or expired.
    /// </summary>
    Task<IssuedAccessToken?> RefreshAsync(string refreshToken, CancellationToken ct);

    /// <summary>Invalidates the refresh token so it cannot be reused (logout).</summary>
    Task RevokeAsync(string refreshToken, CancellationToken ct);
}

public sealed record TokenPair(
    string AccessToken,
    string RefreshToken,
    DateTimeOffset AccessTokenExpiresAt);

public sealed record IssuedAccessToken(
    string AccessToken,
    DateTimeOffset ExpiresAt);
