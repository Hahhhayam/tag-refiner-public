namespace TagRefiner.Domain.Users.Enums;

public enum Provenance
{
    /// <summary>Tag's current level was last set by the analysis pipeline.</summary>
    Auto,

    /// <summary>Tag's current level was last set by a candidate action.</summary>
    Manual,
}
