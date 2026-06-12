using TagRefiner.Domain.Common;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Domain.Users.Events;

public sealed record AnalysisReplaced(
    Guid UserId,
    Guid PreviousAnalysisId,
    IReadOnlyList<ReplacedTag> Tags,
    DateTimeOffset OccurredAt) : IDomainEvent;
