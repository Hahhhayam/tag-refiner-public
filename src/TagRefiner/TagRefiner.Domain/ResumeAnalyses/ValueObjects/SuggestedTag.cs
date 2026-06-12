using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Domain.ResumeAnalyses.ValueObjects;

/// <summary>
/// Transient (SkillId, Level) pair emitted when an analysis completes.
/// Immediately materialised onto the candidate's Profile by the application service.
/// </summary>
public sealed record SuggestedTag(Guid SkillId, Level Level);
