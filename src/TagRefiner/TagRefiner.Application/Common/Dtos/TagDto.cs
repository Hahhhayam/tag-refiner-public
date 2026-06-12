namespace TagRefiner.Application.Common.Dtos;

public sealed record TagDto(
    Guid SkillId,
    string SkillName,
    string Level,
    string Provenance)
{
    public TagDto() : this(Guid.Empty, string.Empty, string.Empty, string.Empty) { }
};
