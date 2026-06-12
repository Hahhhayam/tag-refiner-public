namespace TagRefiner.Domain.ResumeAnalyses.ValueObjects;

/// <summary>
/// A skill name and its surrounding context window as returned by the NER service.
/// </summary>
public sealed record DetectedSkill(string SkillName, int FirstLetterPosition);
