using TagRefiner.Domain.Common;
using TagRefiner.Domain.Users.Enums;

namespace TagRefiner.Domain.Users.ValueObjects;

public sealed record ContactLink
{
    public ContactLinkKind Kind { get; }
    public string Value { get; }

    public ContactLink(ContactLinkKind kind, string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Contact link value cannot be empty.");

        Kind = kind;
        Value = value.Trim();
    }
}
