using AutoMapper;
using MediatR;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Dtos;
using TagRefiner.Domain.Users;

namespace TagRefiner.Application.Users;

public record GetPublicProfile(Guid UserId) : IRequest<GetPublicProfile.Result?>
{
    public sealed record Result(
        Guid Id,
        string DisplayName,
        string? AvatarUrl,
        IReadOnlyList<ContactLinkDto> ContactLinks,
        string? ResumeText,
        IReadOnlyList<TagDto> Tags);
}

internal sealed class GetPublicProfileHandler(
    IUserRepository users,
    ISkillRepository skills,
    IMapper mapper)
    : IRequestHandler<GetPublicProfile, GetPublicProfile.Result?>
{
    public async Task<GetPublicProfile.Result?> Handle(GetPublicProfile req, CancellationToken ct)
    {
        var user = await users.GetAsync(req.UserId, ct);
        if (user is null) return null;

        return new GetPublicProfile.Result(
            user.Id,
            user.Profile.DisplayName.Value,
            user.Profile.Avatar?.Value,
            mapper.Map<IReadOnlyList<ContactLinkDto>>(user.Profile.ContactLinks),
            user.Profile.Resume?.Text,
            await MapTagsAsync(user.Profile.Tags, ct));
    }

    // AutoMapper resolves TagDto.SkillName from a single context item, so a whole
    // collection can't be mapped in one call (every element would share the same
    // resolved name) — each tag is mapped individually with its own lookup result.
    private async Task<IReadOnlyList<TagDto>> MapTagsAsync(IReadOnlyCollection<Tag> tags, CancellationToken ct)
    {
        var skillNames = await skills.LookupByIdsAsync(tags.Select(t => t.SkillId), ct);

        return tags
            .Select(tag =>
            {
                skillNames.TryGetValue(tag.SkillId, out var skillName);
                return mapper.Map<TagDto>(tag, opts => opts.Items[nameof(TagDto.SkillName)] = skillName);
            })
            .ToList()
            .AsReadOnly();
    }
}
