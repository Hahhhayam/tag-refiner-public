using TagRefiner.Application.Common.Abstractions.ExternalServices;
using TagRefiner.Application.Common.Dtos;
using TagRefiner.Application.Users;
using TagRefiner.Domain.ResumeAnalyses;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;
using TagRefiner.Domain.Users;
using TagRefiner.Domain.Users.ValueObjects;
using Profile = AutoMapper.Profile;

namespace TagRefiner.Application.Common.Mappings;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<ContactLink, ContactLinkDto>()
            .ForMember(d => d.Kind, o => o.MapFrom(s => s.Kind.ToString()));

        CreateMap<Tag, TagDto>()
            .ForMember(d => d.SkillName, o => o.MapFrom((src, _, _, ctx) =>
                ctx.Items.TryGetValue(nameof(TagDto.SkillName), out var val) && val is string skillName
                    ? skillName ?? string.Empty
                    : throw new Exception($"ContextItem {nameof(TagDto.SkillName)} not provided")))
            .ForMember(d => d.Level, o => o.MapFrom(s => s.Level.ToString()))
            .ForMember(d => d.Provenance, o => o.MapFrom(s => s.Provenance.ToString()));

        CreateMap<SuggestedTag, TagDto>()
            .ForMember(d => d.SkillName, o => o.MapFrom((src, _, _, ctx) =>
                ctx.Items.TryGetValue(nameof(TagDto.SkillName), out var val) && val is string skillName
                    ? skillName ?? string.Empty
                    : throw new Exception($"ContextItem {nameof(TagDto.SkillName)} not provided")))
            .ForMember(d => d.Level, o => o.MapFrom(s => s.Level.ToString()))
            .ForMember(d => d.Provenance, o => o.MapFrom(_ => "Auto"));

        CreateMap<ResumeAnalysis, GetMyProfile.ShortAnalysis>()
            .ForMember(d => d.Id, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.State, o => o.MapFrom(s => s.Processing.State))
            .ForMember(d => d.DateTime, o => o.MapFrom(s => s.Processing.CompletedAt != null ? s.Processing.CompletedAt : s.Processing.StartedAt))
            .ForMember(d => d.FailureReason, o => o.MapFrom(s => s.Processing.FailureReason))
            ;
        CreateMap<ResumeAnalysis, AnalysisStateChangedDto>()
            .ForMember(d => d.AnalysisId, o => o.MapFrom(s => s.Id))
            .ForMember(d => d.State, o => o.MapFrom(s => s.Processing.State))
            .ForMember(d => d.StartedAt, o => o.MapFrom(s => s.Processing.StartedAt))
            .ForMember(d => d.CompletedAt, o => o.MapFrom(s => s.Processing.CompletedAt))
            .ForMember(d => d.FailureReason, o => o.MapFrom(s => s.Processing.FailureReason))
            ;
    }
}
