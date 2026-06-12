namespace TagRefiner.Application.Common.Dtos;

public sealed record CandidateSummaryDto(
    Guid UserId,
    string DisplayName,
    string? AvatarUrl,
    IReadOnlyList<TagDto> Tags);
