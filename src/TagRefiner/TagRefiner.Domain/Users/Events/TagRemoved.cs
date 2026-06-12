using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Domain.Users.Events;

public sealed record TagRemoved(
    Guid UserId,
    Guid SkillId,
    Level RemovedLevel,
    DateTimeOffset OccurredAt) : IDomainEvent;
