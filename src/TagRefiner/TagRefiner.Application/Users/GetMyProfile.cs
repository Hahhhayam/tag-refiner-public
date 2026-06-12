using AutoMapper;
using MediatR;
using System.Runtime.CompilerServices;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Dtos;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Users;

namespace TagRefiner.Application.Users;

public record GetMyProfile : IRequest<GetMyProfile.Result>
{
    public sealed record Result(
        Guid Id,
        string Email,
        string DisplayName,
        string? AvatarUrl,
        IReadOnlyList<ContactLinkDto> ContactLinks,
        string? ResumeText,
        IReadOnlyList<TagDto> Tags,
        ShortAnalysis? Analysis);

    public sealed record ShortAnalysis(
        Guid Id,
        AnalysisState State,
        DateTimeOffset? DateTime,
        string? FailureReason)
    {
        public ShortAnalysis() : this(default, default, default, default) { }
    };
}

internal sealed class GetMyProfileHandler(
    ICurrentUser currentUser,
    IUserRepository users,
    ISkillRepository skills,
    IResumeAnalysisRepository analyses,
    IMapper mapper)
    : IRequestHandler<GetMyProfile, GetMyProfile.Result>
{
    public async Task<GetMyProfile.Result> Handle(GetMyProfile req, CancellationToken ct)
    {
        var user = await users.GetAsync(currentUser.UserId, ct)
            ?? throw new NotFoundException(nameof(User), currentUser.UserId);

        var activeAnalysis = await analyses.GetLatestAsync(user.Id, ct);

        return new GetMyProfile.Result(
            user.Id,
            user.Email.Value,
            user.Profile.DisplayName.Value,
            user.Profile.Avatar?.Value,
            mapper.Map<IReadOnlyList<ContactLinkDto>>(user.Profile.ContactLinks),
            user.Profile.Resume?.Text,
            await MapUserTagsAsync(user, ct).ToListAsync(ct),
            mapper.Map<GetMyProfile.ShortAnalysis?>(activeAnalysis));
    }

    private async IAsyncEnumerable<TagDto> MapUserTagsAsync(User user, [EnumeratorCancellation] CancellationToken ct)
    {
        var userTags = user.Profile.Tags;
        var skillNames = await skills.LookupByIdsAsync([.. userTags.Select(t => t.SkillId)], ct);
        foreach (var tag in userTags)
        {
            skillNames.TryGetValue(tag.SkillId, out var skillName);
            yield return mapper.Map<TagDto>(tag, opts => opts.Items[nameof(TagDto.SkillName)] = skillName);
        }
    }
}