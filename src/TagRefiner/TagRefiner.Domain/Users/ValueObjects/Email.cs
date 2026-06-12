using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Users.ValueObjects;

public sealed record Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Email cannot be empty.");

        var normalized = value.Trim().ToLowerInvariant();

        if (!normalized.Contains('@') || normalized.Length > 256)
            throw new DomainException("Email format is invalid.");

        Value = normalized;
    }
}
