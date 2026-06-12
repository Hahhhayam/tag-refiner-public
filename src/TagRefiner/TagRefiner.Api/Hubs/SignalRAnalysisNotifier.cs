using Microsoft.AspNetCore.SignalR;
using TagRefiner.Application.Common.Abstractions.ExternalServices;

namespace TagRefiner.Api.Hubs;

internal sealed class SignalRAnalysisNotifier(IHubContext<AnalysisHub> hub) : IAnalysisNotifier
{
    public Task NotifySkillSuggested(SkillSuggestedDto dto, CancellationToken ct = default)
        => hub.Clients
              .Group(AnalysisHub.GroupName(dto.AnalysisId.ToString()))
              .SendAsync("AnalysisSkillSuggested", dto, ct);

    public Task NotifyStateChangedAsync(AnalysisStateChangedDto dto, CancellationToken ct = default)
        => hub.Clients
              .Group(AnalysisHub.GroupName(dto.AnalysisId.ToString()))
              .SendAsync("AnalysisStateChanged", dto, ct);
}
