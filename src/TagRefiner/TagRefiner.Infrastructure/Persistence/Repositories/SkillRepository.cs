using Microsoft.EntityFrameworkCore;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Domain.Skills;
using TagRefiner.Domain.Skills.ValueObjects;

namespace TagRefiner.Infrastructure.Persistence.Repositories;

internal sealed class SkillRepository(TagRefinerDbContext db) : ISkillRepository
{
    public Task<Skill?> GetAsync(Guid id, CancellationToken ct) =>
        db.Skills.FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<IReadOnlyList<Skill>> GetAllAsync(CancellationToken ct)
    {
        var result = await db.Skills.OrderBy(s => s.CanonicalName.Value).ToListAsync(ct);
        return result.AsReadOnly();
    }

    public async Task<IReadOnlyList<Skill>> SearchByNameAsync(string text, CancellationToken ct)
    {
        var result = await db.Skills
            .Where(s => s.CanonicalName.Value.Contains(text))
            .ToListAsync(ct);

        return result.AsReadOnly();
    }

    public Task<Skill?> GetByNameAsync(SkillName name, CancellationToken ct) =>
        db.Skills.FirstOrDefaultAsync(s => s.CanonicalName.Value == name.Value, ct);

    public Task<bool> NameExistsAsync(SkillName name, CancellationToken ct) =>
        db.Skills.AnyAsync(s => s.CanonicalName.Value == name.Value, ct);

    public async Task<IReadOnlyList<Skill>> GetByIdsAsync(IReadOnlyList<Guid> ids, CancellationToken ct)
    {
        var result = await db.Skills
            .Where(s => ids.Contains(s.Id))
            .ToListAsync(ct);

        return result.AsReadOnly();
    }

    public async Task AddAsync(Skill skill, CancellationToken ct) =>
        await db.Skills.AddAsync(skill, ct);

    public async Task<Skill> GetOrCatalogueAsync(SkillName name, CancellationToken ct)
    {
        var existing = await GetByNameAsync(name, ct);
        if (existing is not null) return existing;

        var skill = Skill.Catalogue(name);
        await db.Skills.AddAsync(skill, ct);

        try
        {
            await db.SaveChangesAsync(ct);
            return skill;
        }
        catch (DbUpdateException)
        {
            // Lost the race — another request catalogued this name first and committed before us.
            db.Entry(skill).State = EntityState.Detached;

            var winner = await GetByNameAsync(name, ct);
            if (winner is null) throw;

            return winner;
        }
    }

    public async Task<Dictionary<Guid, string>> LookupByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        return await db.Skills.Where(s => ids.Contains(s.Id)).ToDictionaryAsync(k => k.Id, v => v.CanonicalName.Value, ct);
    }

    public async Task<Dictionary<SkillName, Guid>> LookupByNamesAsync(IEnumerable<SkillName> names, CancellationToken ct)
    {
        var values = names.Select(n => n.Value).ToList();

        var matches = await db.Skills
            .Where(s => values.Contains(s.CanonicalName.Value))
            .ToListAsync(ct);

        return matches.ToDictionary(s => s.CanonicalName, s => s.Id);
    }
}
