using System.Text;
using TagRefiner.Domain.Common;

namespace TagRefiner.Domain.Users.ValueObjects;

public sealed record Resume
{
    private const int MaxSizeBytes = 500 * 1024;

    public string Text { get; }

    public Resume(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new DomainException("Resume text cannot be empty.");

        if (Encoding.UTF8.GetByteCount(text) > MaxSizeBytes)
            throw new DomainException("Resume must not exceed 500 KB.");

        Text = text;
    }
}
