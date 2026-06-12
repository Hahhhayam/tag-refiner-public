using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.ResumeAnalyses.Events;

public record NerAnalysisCompleted(
    Guid ResumeAnalysisId,
    IEnumerable<string> SkillNames,
    DateTimeOffset CompletedAt) : IDomainEvent;
