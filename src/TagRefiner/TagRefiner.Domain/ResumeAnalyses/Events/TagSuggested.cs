using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;

namespace TagRefiner.Domain.ResumeAnalyses.Events;

public record TagSuggested(
    Guid ResumeAnalysisId,
    SuggestedTag Tag,
    DateTimeOffset CompletedAt) : IDomainEvent;
