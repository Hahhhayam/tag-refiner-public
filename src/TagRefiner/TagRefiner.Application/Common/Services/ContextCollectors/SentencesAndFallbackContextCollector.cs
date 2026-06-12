using TagRefiner.Application.Common.Abstractions.Services;
using TagRefiner.Domain.ResumeAnalyses.ValueObjects;

namespace TagRefiner.Application.Common.Services.ContextCollectors;

[Obsolete("Bad practice to divide 3.5 years into [(3.), (5 years..)]")]
internal class SentencesAndFallbackContextCollector : IContextCollector
{
    // Resumes are rarely written in punctuated prose — bullet points, headers and line
    // breaks divide ideas just as often as periods do. When no nearby terminator exists,
    // a "sentence" can balloon to span huge chunks of the document; once the combined
    // context grows past this size we abandon sentence-splitting and fall back to a
    // small fixed window around the match instead.
    private const int MaxContextLength = 300;
    private const int FallbackRadius = 150;

    // Returns the sentence containing charIndex plus the sentence before and after it,
    // giving the classifier enough surrounding context without the full document.
    public AnalysysContext Collect(string text, int charIndex)
    {
        if (string.IsNullOrEmpty(text) || charIndex < 0 || charIndex >= text.Length)
            return new([]);

        var current = GetSentence(text, charIndex);
        var context = new List<string> { current.content };

        if (current.start > 0)
            context.Insert(0, GetSentence(text, current.start - 1).content);

        if (current.end < text.Length)
            context.Add(GetSentence(text, current.end).content);

        return context.Sum(s => s.Length) <= MaxContextLength
            ? new(context)
            : new([GetWindow(text, charIndex)]);
    }

    private string GetWindow(string text, int charIndex)
    {
        var start = Math.Max(0, charIndex - FallbackRadius);
        var end = Math.Min(text.Length, charIndex + FallbackRadius);
        return text[start..end];
    }

    private (string content, int start, int end) GetSentence(string text, int from)
    {
        var start = FindSentenceStart(text, from);
        var end = FindSentenceEnd(text, from);
        return (text[start..end], start, end);
    }

    private int FindSentenceStart(string text, int from)
    {
        for (var i = from - 1; i >= 0; i--)
        {
            if (!IsTerminator(text[i])) continue;

            var start = i + 1;
            while (start < text.Length && char.IsWhiteSpace(text[start]))
                start++;

            return start;
        }
        return 0;
    }

    private int FindSentenceEnd(string text, int from)
    {
        for (var i = from; i < text.Length; i++)
        {
            if (IsTerminator(text[i]))
                return i + 1;
        }
        return text.Length;
    }

    private static bool IsTerminator(char c) => c is '.' or '!' or '?' or '\n' or '\r';
}
