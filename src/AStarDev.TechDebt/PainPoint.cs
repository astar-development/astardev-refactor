namespace AStarDev.TechDebt;

/// <summary>How much pain a piece of technical debt causes.</summary>
public enum PainPoint
{
    /// <summary>Barely noticeable.</summary>
    Low,

    /// <summary>Slows work down.</summary>
    Medium,

    /// <summary>Regularly gets in the way.</summary>
    High,

    /// <summary>Must be resolved urgently.</summary>
    Critical
}
