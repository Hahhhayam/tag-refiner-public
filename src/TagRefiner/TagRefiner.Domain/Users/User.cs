using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;
using TagRefiner.Domain.Users.Enums;
using TagRefiner.Domain.Users.Events;
using TagRefiner.Domain.Users.ValueObjects;

namespace TagRefiner.Domain.Users;

public sealed class User : AggregateRoot<Guid>
{
    public Email Email { get; private set; } = null!;
    public PasswordHash PasswordHash { get; private set; } = null!;
    public Profile Profile { get; private set; } = null!;

    private readonly List<ManualOverride> _manualOverrides = [];
    public IReadOnlyCollection<ManualOverride> ManualOverrides => _manualOverrides.AsReadOnly();


    private User() { } // ORM only

    public static User Register(Email email, PasswordHash passwordHash, DisplayName displayName)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = passwordHash,
            Profile = new Profile(Guid.NewGuid(), displayName),
        };

        user.Raise(new UserRegistered(user.Id, email.Value, DateTimeOffset.UtcNow));
        return user;
    }


    public void UpdateDisplayName(DisplayName name)
    {
        Profile.UpdateDisplayName(name);
        Raise(new ProfileUpdated(Id, [nameof(Profile.DisplayName)], DateTimeOffset.UtcNow));
    }

    public void SetAvatar(AvatarUrl avatar)
    {
        Profile.SetAvatar(avatar);
        Raise(new ProfileUpdated(Id, [nameof(Profile.Avatar)], DateTimeOffset.UtcNow));
    }

    public void RemoveAvatar()
    {
        Profile.SetAvatar(null);
        Raise(new ProfileUpdated(Id, [nameof(Profile.Avatar)], DateTimeOffset.UtcNow));
    }

    public void AddContactLink(ContactLink link)
    {
        Profile.AddContactLink(link);
        Raise(new ProfileUpdated(Id, [nameof(Profile.ContactLinks)], DateTimeOffset.UtcNow));
    }

    public void RemoveContactLink(ContactLinkKind kind, string value)
    {
        Profile.RemoveContactLink(kind, value);
        Raise(new ProfileUpdated(Id, [nameof(Profile.ContactLinks)], DateTimeOffset.UtcNow));
    }

    public void UploadResume(Resume resume, Guid analysisId, Guid? previousAnalysisId = null)
    {
        Profile.SetResume(resume);
        Raise(new ResumeUploaded(Id, analysisId, DateTimeOffset.UtcNow));

        if (previousAnalysisId is { } oldAnalysisId)
        {
            var tags = Profile.Tags
                .Select(t => new ReplacedTag(t.SkillId, t.Level, t.Provenance))
                .ToList();

            Raise(new AnalysisReplaced(Id, oldAnalysisId, tags, DateTimeOffset.UtcNow));
        }

        Profile.ResetTags();
    }

    public void ApplyAnalysisResults(Guid analysisId, IReadOnlyCollection<SuggestedTag> suggestedTags)
    {
        foreach (var tag in suggestedTags)
            Profile.ApplyAutoTag(tag.SkillId, tag.Level);

        Raise(new AnalysisResultsApplied(Id, analysisId, suggestedTags.Count, DateTimeOffset.UtcNow));
    }

    public void AddManualTag(Guid skillId, Level level)
    {
        Profile.AddTag(skillId, level, Provenance.Manual);
        _manualOverrides.Add(new ManualOverride(skillId, ManualOverrideKind.Add, null, level, DateTimeOffset.UtcNow));
        Raise(new TagAddedManually(Id, skillId, level, DateTimeOffset.UtcNow));
    }

    public void ChangeTagLevel(Guid skillId, Level newLevel)
    {
        var oldLevel = Profile.GetTagLevel(skillId);
        Profile.ChangeTagLevel(skillId, newLevel);
        _manualOverrides.Add(new ManualOverride(skillId, ManualOverrideKind.LevelChange, oldLevel, newLevel, DateTimeOffset.UtcNow));
        Raise(new TagLevelChanged(Id, skillId, oldLevel, newLevel, DateTimeOffset.UtcNow));
    }

    public void RemoveTag(Guid skillId)
    {
        var level = Profile.GetTagLevel(skillId);
        Profile.RemoveTag(skillId);
        _manualOverrides.Add(new ManualOverride(skillId, ManualOverrideKind.Remove, level, null, DateTimeOffset.UtcNow));
        Raise(new TagRemoved(Id, skillId, level, DateTimeOffset.UtcNow));
    }
}
