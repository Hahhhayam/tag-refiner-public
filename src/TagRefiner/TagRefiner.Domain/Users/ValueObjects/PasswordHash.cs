using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Users.ValueObjects;

/// <summary>
/// BCrypt hash of the candidate's password. Never exposed outside the User aggregate.
/// </summary>
public sealed record PasswordHash
{
    public string Value { get; }

    public PasswordHash(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Password hash cannot be empty.");

        Value = value;
    }
}
