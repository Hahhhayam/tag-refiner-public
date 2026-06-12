using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.ResumeAnalyses.Events;

public sealed record ResumeAnalysisCancelled(
    Guid AnalysisId,
    Guid UserId,
    DateTimeOffset OccurredAt) : IDomainEvent;
