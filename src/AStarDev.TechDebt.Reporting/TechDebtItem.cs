namespace AStarDev.TechDebt.Reporting;

/// <summary>One use of <see cref="TechDebtAttribute"/> found by <see cref="TechDebtScanner"/>.</summary>
/// <param name="project">The name of the assembly that contains the debt.</param>
/// <param name="member">The full name of the annotated type or member.</param>
/// <param name="painPoint">How much pain the debt causes.</param>
/// <param name="estimatedResolutionHours">Estimated hours needed to resolve the debt.</param>
/// <param name="description">What needs to change, and why.</param>
public sealed class TechDebtItem(string project, string member, PainPoint painPoint, int estimatedResolutionHours, string? description)
{
    /// <summary>The name of the assembly that contains the debt.</summary>
    public string Project { get; } = project;

    /// <summary>The full name of the annotated type or member, or the assembly name for assembly-level debt.</summary>
    public string Member { get; } = member;

    /// <summary>How much pain the debt causes.</summary>
    public PainPoint PainPoint { get; } = painPoint;

    /// <summary>Estimated hours needed to resolve the debt.</summary>
    public int EstimatedResolutionHours { get; } = estimatedResolutionHours;

    /// <summary>What needs to change, and why.</summary>
    public string? Description { get; } = description;
}
