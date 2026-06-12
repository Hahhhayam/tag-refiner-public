using TagRefiner.Domain.Common;
using TagRefiner.Domain.Skills.Events;
using TagRefiner.Domain.Skills.ValueObjects;

namespace TagRefiner.Domain.Skills;

public sealed class Skill : AggregateRoot<Guid>
{
    public SkillName CanonicalName { get; private set; } = null!;

    private Skill() { } // ORM only

    public static Skill Catalogue(SkillName name)
    {
        var skill = new Skill
        {
            Id = Guid.NewGuid(),
            CanonicalName = name,
        };

        skill.Raise(new SkillCatalogued(skill.Id, name.Value, DateTimeOffset.UtcNow));
        return skill;
    }
}
