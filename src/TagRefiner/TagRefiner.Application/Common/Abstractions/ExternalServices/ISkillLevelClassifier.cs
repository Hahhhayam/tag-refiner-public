using TagRefiner.Domain.ResumeAnalyses.ValueObjects;

namespace TagRefiner.Application.Common.Abstractions.ExternalServices;

/// <summary>
/// Publishes a skill-level classification request to the message queue.
/// The LLM service consumes the message asynchronously and posts results
/// back to the TagRefiner callback endpoint.
/// </summary>
public interface ISkillLevelClassifier
{
    Task PublishAsync(Guid llmAnalysisId, Guid analysisId, string skillName, AnalysysContext contextWindow, CancellationToken ct);
}
