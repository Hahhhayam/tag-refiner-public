using TagRefiner.Application.Common.Dtos;

namespace TagRefiner.Application.Common.Abstractions.ExternalServices;

public record AnalysisStateChangedDto(
    Guid AnalysisId,
    string State,
    DateTimeOffset? StartedAt,
    DateTimeOffset? CompletedAt,
    string? FailureReason)
{
    public AnalysisStateChangedDto() : this(Guid.Empty, string.Empty, null, null, null) { }
};

public record SkillSuggestedDto(Guid AnalysisId,
    TagDto Tag)
{
    public SkillSuggestedDto() : this(Guid.Empty, default!) { }
};

public interface IAnalysisNotifier
{
    Task NotifyStateChangedAsync(AnalysisStateChangedDto dto, CancellationToken ct = default);
    Task NotifySkillSuggested(SkillSuggestedDto dto, CancellationToken ct = default);
}
