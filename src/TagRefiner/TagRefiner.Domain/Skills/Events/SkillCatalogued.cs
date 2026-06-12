using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Skills.Events;

public sealed record SkillCatalogued(
    Guid SkillId,
    string CanonicalName,
    DateTimeOffset OccurredAt) : IDomainEvent;
