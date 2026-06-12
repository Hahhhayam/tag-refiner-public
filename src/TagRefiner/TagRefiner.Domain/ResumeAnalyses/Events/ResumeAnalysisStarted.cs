using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.ResumeAnalyses.Events;

public sealed record ResumeAnalysisStarted(
    Guid AnalysisId,
    Guid UserId,
    DateTimeOffset OccurredAt) : IDomainEvent;
