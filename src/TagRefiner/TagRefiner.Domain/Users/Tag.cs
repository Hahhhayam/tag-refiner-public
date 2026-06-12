using TagRefiner.Domain.Common;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.Users.Enums;

namespace TagRefiner.Domain.Users;

public sealed class Tag : Entity<Guid>
{
    public Guid SkillId { get; private set; }
    public Level Level { get; private set; }
    public Provenance Provenance { get; private set; }

    private Tag() { } // ORM only

    internal Tag(Guid id, Guid skillId, Level level, Provenance provenance)
    {
        Id = id;
        SkillId = skillId;
        Level = level;
        Provenance = provenance;
    }

    internal void UpdateLevel(Level level, Provenance provenance)
    {
        Level = level;
        Provenance = provenance;
    }
}
