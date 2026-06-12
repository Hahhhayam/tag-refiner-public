using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TagRefiner.Api.Hubs;

[Authorize]
public sealed class AnalysisHub : Hub
{
    /// <summary>Subscribe to real-time updates for a specific analysis.</summary>
    public Task JoinAnalysis(string analysisId)
        => Groups.AddToGroupAsync(Context.ConnectionId, GroupName(analysisId));

    /// <summary>Unsubscribe from updates for a specific analysis.</summary>
    public Task LeaveAnalysis(string analysisId)
        => Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(analysisId));

    public static string GroupName(string analysisId) => $"analysis:{analysisId}";
}
