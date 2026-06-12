using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Users.Enums;

namespace TagRefiner.Domain.Users.ValueObjects;

/// <summary>
/// Immutable audit record of a single manual tag action performed by the candidate.
/// </summary>
public sealed record ManualOverride(
    Guid SkillId,
    ManualOverrideKind Kind,
    Level? OldLevel,
    Level? NewLevel,
    DateTimeOffset OccurredAt);
