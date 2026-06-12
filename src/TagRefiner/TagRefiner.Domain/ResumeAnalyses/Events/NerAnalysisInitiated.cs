using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.ResumeAnalyses.Events;

/// <summary>
/// Raised when a NerAnalysis record is created in Initial state.
/// A job handler will pick this up and publish the request to the message queue.
/// </summary>
public sealed record NerAnalysisInitiated(
    Guid AnalysisId,
    Guid NerAnalysisId,
    DateTimeOffset OccurredAt) : IDomainEvent;
