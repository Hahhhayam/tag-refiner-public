using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Skills.ValueObjects;

/// <summary>
/// Canonical, case-folded and trimmed skill name (rule 11).
/// </summary>
public sealed class SkillName : IEquatable<SkillName>
{
    public string Value { get; private set; } = null!;

    private SkillName() { } // ORM only

    public SkillName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Skill name cannot be empty.");

        Value = value.Trim().ToLowerInvariant();
    }

    public bool Equals(SkillName? other) =>
        other is not null && Value == other.Value;

    public override bool Equals(object? obj) =>
        obj is SkillName other && Equals(other);

    public override int GetHashCode() =>
        Value.GetHashCode(StringComparison.Ordinal);

    public override string ToString() => Value;

    public static bool operator ==(SkillName? left, SkillName? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(SkillName? left, SkillName? right) =>
        !(left == right);
}
