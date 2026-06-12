using AutoMapper;
using MediatR;
using TagRefiner.Application.Common;
using TagRefiner.Application.Common.Abstractions.ExternalServices;
using TagRefiner.Application.Common.Abstractions.Repositories;
using TagRefiner.Application.Common.Dtos;
using TagRefiner.Domain.ResumeAnalyses.Events;

namespace TagRefiner.Application.ResumeAnalyses.EventHandlers;

internal class NotifySkillSuggested(
    IAnalysisNotifier notifier,
    IMapper mapper,
    ISkillRepository skills
    ) : INotificationHandler<DomainEventNotification<TagSuggested>>
{
    public async Task Handle(DomainEventNotification<TagSuggested> notification, CancellationToken cancellationToken)
    {
        var skillname = (await skills.GetAsync(notification.Event.Tag.SkillId, cancellationToken)
                ?? throw new Exception())
                .CanonicalName.Value;
        await notifier.NotifySkillSuggested(new(notification.Event.ResumeAnalysisId,
            mapper.Map<TagDto>(notification.Event.Tag, async opt =>
            {
                opt.Items[nameof(TagDto.SkillName)] = skillname;
            })
        ), cancellationToken);
    }
}
