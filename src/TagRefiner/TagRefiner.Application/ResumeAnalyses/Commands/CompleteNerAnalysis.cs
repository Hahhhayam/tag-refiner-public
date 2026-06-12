using MediatR;
using System.Text.Json;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Application.Common.Exceptions;
using TagRefiner.Domain.ResumeAnalyses;
using TagRefiner.Domain.ResumeAnalyses.Enums;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;
using TagRefiner.Domain.Skills.ValueObjects;

namespace TagRefiner.Application.ResumeAnalyses.Commands;

/// <summary>
/// Posted by the NER Python service via the callback endpoint when skill recognition completes.
/// Records NER results on the aggregate, extracts context windows, ensures skills are catalogued,
/// and creates LlmAnalysis records for each detected skill.
/// </summary>
public record CompleteNerAnalysis(
    Guid AnalysisId,
    Guid NerAnalysisId,
    IReadOnlyList<FoundSkillDto> Skills) : IRequest<Unit>;

public sealed record FoundSkillDto(string SkillName, int FirstLetterPosition);

internal sealed class CompleteNerAnalysisHandler(
    IResumeAnalysisRepository analyses,
    ISkillRepository skills,
    IUnitOfWork uow,
    IContextCollector contextCollector)
    : IRequestHandler<CompleteNerAnalysis, Unit>
{
    public async Task<Unit> Handle(CompleteNerAnalysis req, CancellationToken ct)
    {
        var analysis = await analyses.GetAsync(req.AnalysisId, ct)
            ?? throw new NotFoundException(nameof(ResumeAnalysis), req.AnalysisId);

        // Analysis was cancelled while the NER service was processing — discard results.
        if (analysis.Processing.State == AnalysisState.Cancelled)
            return Unit.Value;

        try
        {
            var detectedSkills = req.Skills
                .Select(s => new DetectedSkill(s.SkillName, s.FirstLetterPosition))
                .ToList()
                .AsReadOnly();

            var responseJson = JsonSerializer.Serialize(req.Skills);
            analysis.CompleteNerAnalysis(responseJson, detectedSkills);

            var skillMap = await EnsureSkillsCataloguedAsync(req.Skills, ct);

            var llmData = detectedSkills
                .Select(d => (
                    skillMap[d.SkillName],
                    contextCollector.Collect(analysis.ResumeSnapshot.Text, d.FirstLetterPosition).Context))
                .ToList();

            analysis.InitiateLlmAnalyses(llmData);
            await analyses.UpdateAsync(analysis, ct);
            await uow.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            analysis.Fail(ex.Message);
            await analyses.UpdateAsync(analysis, ct);
            await uow.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }

    private async Task<Dictionary<string, Guid>> EnsureSkillsCataloguedAsync(
        IReadOnlyList<FoundSkillDto> found,
        CancellationToken ct)
    {
        var skillMap = new Dictionary<string, Guid>(StringComparer.OrdinalIgnoreCase);
        var names = found.Select(r => new SkillName(r.SkillName));
        var existing = await skills.LookupByNamesAsync(names, ct);

        foreach (var dto in found)
        {
            var name = new SkillName(dto.SkillName);
            skillMap[dto.SkillName] = existing.TryGetValue(name, out var id)
                ? id
                : (await skills.GetOrCatalogueAsync(name, ct)).Id;
        }

        return skillMap;
    }
}
