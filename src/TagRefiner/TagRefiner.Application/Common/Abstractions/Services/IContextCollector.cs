using TagRefiner.Domain.ResumeAnalyses.ValueObjects;

namespace TagRefiner.Application.Common.Abstractions.Services;

internal interface IContextCollector
{
    AnalysysContext Collect(string text, int charIndex);
}
