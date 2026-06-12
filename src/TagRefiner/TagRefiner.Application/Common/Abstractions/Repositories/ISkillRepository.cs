using TagRefiner.Domain.Skills;
using TagRefiner.Domain.Skills.ValueObjects;

namespace TagRefiner.Application.Common.Abstractions.Repositories;

public interface ISkillRepository
{
    Task<Skill?> GetAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<Skill>> GetAllAsync(CancellationToken ct);

    /// <summary>
    /// Returns skills whose canonical name contains <paramref name="text"/> (case-insensitive),
    /// filtered at the database so only candidate matches are pulled into memory for ranking.
    /// </summary>
    Task<IReadOnlyList<Skill>> SearchByNameAsync(string text, CancellationToken ct);
    Task<Skill?> GetByNameAsync(SkillName name, CancellationToken ct);
    Task<bool> NameExistsAsync(SkillName name, CancellationToken ct);
    Task<IReadOnlyList<Skill>> GetByIdsAsync(IReadOnlyList<Guid> ids, CancellationToken ct);
    Task<Dictionary<Guid, string>> LookupByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct);
    Task<Dictionary<SkillName, Guid>> LookupByNamesAsync(IEnumerable<SkillName> names, CancellationToken ct);
    Task AddAsync(Skill skill, CancellationToken ct);

    /// <summary>
    /// Returns the catalogued skill for <paramref name="name"/>, creating it if it doesn't exist yet.
    /// Safe under concurrent callers racing to catalogue the same new skill name.
    /// </summary>
    Task<Skill> GetOrCatalogueAsync(SkillName name, CancellationToken ct);
}
