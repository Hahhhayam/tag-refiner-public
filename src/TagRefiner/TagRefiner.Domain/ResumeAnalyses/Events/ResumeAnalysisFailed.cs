using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.ResumeAnalyses.Events;

public sealed record ResumeAnalysisFailed(
    Guid AnalysisId,
    Guid UserId,
    string Reason,
    DateTimeOffset OccurredAt) : IDomainEvent;
