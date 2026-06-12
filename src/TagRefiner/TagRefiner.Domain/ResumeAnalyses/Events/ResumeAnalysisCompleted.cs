using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.ResumeAnalyses.Events;

public sealed record ResumeAnalysisCompleted(
    Guid AnalysisId,
    Guid UserId,
    int TagCount,
    DateTimeOffset OccurredAt) : IDomainEvent;
