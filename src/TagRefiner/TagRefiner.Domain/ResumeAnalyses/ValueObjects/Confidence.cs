namespace TagRefiner.Domain.ResumeAnalyses.ValueObjects;

public sealed record Confidence
{
    public double Value { get; }
    public Confidence(double value)
    {
        if (value < 0 || value > 1)
            throw new ArgumentOutOfRangeException(nameof(value), "Confidence must be between 0 and 1.");
        Value = value;
    }
}