using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Users.ValueObjects;

public sealed record DisplayName
{
    public string Value { get; }

    public DisplayName(string value)
    {
        var trimmed = value?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(trimmed))
            throw new DomainException("Display name cannot be empty.");

        if (trimmed.Length > 256)
            throw new DomainException("Display name must be at most 256 characters.");

        Value = trimmed;
    }
}
