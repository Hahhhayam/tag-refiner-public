using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Domain.ResumeAnalyses.ValueObjects;

public sealed record TagData(Guid SkillId, string SkillName, Level Level, double Confidence);
