namespace TagRefiner.Application.Common.Abstractions.ExternalServices;

/// <summary>
/// Publishes a skill-recognition request to the message queue.
/// The NER service consumes the message asynchronously and posts results
/// back to the TagRefiner callback endpoint.
/// </summary>
public interface ISkillRecognizerService
{
    Task PublishAsync(Guid nerAnalysisId, Guid analysisId, string resumeText, CancellationToken ct);
}
