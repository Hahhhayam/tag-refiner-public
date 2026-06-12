using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.ResumeAnalyses.Events;

/// <summary>
/// Raised when one or more LlmAnalysis records are created in Initial state
/// after NER results arrive.  A job handler will dispatch each to the queue.
/// </summary>
public sealed record LlmAnalysesInitiated(
    Guid AnalysisId,
    IReadOnlyList<Guid> LlmAnalysisIds,
    DateTimeOffset OccurredAt) : IDomainEvent;
