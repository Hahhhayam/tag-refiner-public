using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;

namespace TagRefiner.Application.Common.Services.ContextCollectors;

internal class RadiusContextCollector : IContextCollector
{
    private const int FallbackRadius = 150;

    public AnalysysContext Collect(string text, int charIndex)
    {
        var start = Math.Max(0, charIndex - FallbackRadius);
        var taken = charIndex - start;
        var end = Math.Min(text.Length, charIndex + taken);
        return new([text[start..end]]);
    }
}
