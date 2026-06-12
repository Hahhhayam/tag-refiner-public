using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Users.Enums;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Domain.Users;

public sealed class Profile : Entity<Guid>
{
    public DisplayName DisplayName { get; private set; } = null!;
    public AvatarUrl? Avatar { get; private set; }
    public Resume? Resume { get; private set; }

    private readonly List<ContactLink> _contactLinks = [];
    public IReadOnlyCollection<ContactLink> ContactLinks => _contactLinks;

    private readonly List<Tag> _tags = [];
    public IReadOnlyCollection<Tag> Tags => _tags;


    private Profile() { } // ORM only

    internal Profile(Guid id, DisplayName displayName)
    {
        Id = id;
        DisplayName = displayName;
    }


    internal void UpdateDisplayName(DisplayName name) => DisplayName = name;

    internal void SetAvatar(AvatarUrl? avatar) => Avatar = avatar;

    internal void AddContactLink(ContactLink link)
    {
        if (_contactLinks.Any(c => c.Kind == link.Kind && c.Value == link.Value))
            throw new DomainException("A contact link with the same kind and value already exists on this profile.");

        _contactLinks.Add(link);
    }

    internal void RemoveContactLink(ContactLinkKind kind, string value)
    {
        var link = _contactLinks.FirstOrDefault(c => c.Kind == kind && c.Value == value)
            ?? throw new DomainException("Contact link not found.");

        _contactLinks.Remove(link);
    }

    internal void SetResume(Resume resume) => Resume = resume;


    internal void ApplyAutoTag(Guid skillId, Level level)
    {
        var existing = _tags.FirstOrDefault(t => t.SkillId == skillId);

        if (existing is null)
            _tags.Add(new Tag(Guid.NewGuid(), skillId, level, Provenance.Auto));
        else
            existing.UpdateLevel(level, Provenance.Auto);
    }

    internal void AddTag(Guid skillId, Level level, Provenance provenance)
    {
        if (_tags.Any(t => t.SkillId == skillId))
            throw new DomainException("A tag for this skill already exists on the profile.");

        _tags.Add(new Tag(Guid.NewGuid(), skillId, level, provenance));
    }

    internal Level GetTagLevel(Guid skillId)
    {
        var tag = _tags.FirstOrDefault(t => t.SkillId == skillId)
            ?? throw new DomainException("Tag not found.");

        return tag.Level;
    }

    internal void ChangeTagLevel(Guid skillId, Level level)
    {
        var tag = _tags.FirstOrDefault(t => t.SkillId == skillId)
            ?? throw new DomainException("Tag not found.");

        tag.UpdateLevel(level, Provenance.Manual);
    }

    internal void RemoveTag(Guid skillId)
    {
        var tag = _tags.FirstOrDefault(t => t.SkillId == skillId)
            ?? throw new DomainException("Tag not found.");

        _tags.Remove(tag);
    }

    internal void ResetTags()
    {
        _tags.Clear();
    }
}
