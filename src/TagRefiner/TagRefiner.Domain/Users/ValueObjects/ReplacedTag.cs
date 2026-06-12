using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Users.Enums;

namespace TagRefiner.Domain.Users.ValueObjects;

public sealed record ReplacedTag(Guid SkillId, Level Level, Provenance Provenance);
