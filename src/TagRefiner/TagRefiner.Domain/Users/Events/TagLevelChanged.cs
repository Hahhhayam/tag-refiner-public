using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Domain.Users.Events;

public sealed record TagLevelChanged(
    Guid UserId,
    Guid SkillId,
    Level OldLevel,
    Level NewLevel,
    DateTimeOffset OccurredAt) : IDomainEvent;
