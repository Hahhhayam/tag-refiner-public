using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;

namespace TagRefiner.Domain.Users.Events;

public sealed record TagAddedManually(
    Guid UserId,
    Guid SkillId,
    Level Level,
    DateTimeOffset OccurredAt) : IDomainEvent;
