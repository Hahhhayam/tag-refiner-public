using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Users.ValueObjects;

public sealed record AvatarUrl
{
    public string Value { get; }

    public AvatarUrl(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Avatar URL cannot be empty.");

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) || uri.Scheme != "https")
            throw new DomainException("Avatar must be an absolute HTTPS URL.");

        Value = value;
    }
}
