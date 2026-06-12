namespace TagRefiner.Infrastructure.Auth;

/// <summary>
/// Infrastructure-only entity that persists hashed refresh tokens.
/// Not part of the domain model.
/// </summary>
public sealed class RefreshToken
{
    public Guid Id { get; init; }
    public Guid UserId { get; init; }
    public string TokenHash { get; init; } = null!;
    public DateTimeOffset ExpiresAt { get; init; }
    public DateTimeOffset? RevokedAt { get; private set; }

    public bool IsActive => RevokedAt is null && DateTimeOffset.UtcNow < ExpiresAt;

    public void Revoke() => RevokedAt = DateTimeOffset.UtcNow;
}
