using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Users.Events;

public sealed record AnalysisResultsApplied(
    Guid UserId,
    Guid AnalysisId,
    int TagCount,
    DateTimeOffset OccurredAt) : IDomainEvent;
