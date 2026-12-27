namespace AStarDev.TechDebt.Reporting;

/// <summary>The technical debt found by a scan.</summary>
/// <param name="items">The debt that was found.</param>
/// <param name="projects">The names of the assemblies that were scanned, including those without debt.</param>
public sealed class TechDebtReport(IReadOnlyList<TechDebtItem> items, IReadOnlyList<string> projects)
{
    /// <summary>The debt that was found.</summary>
    public IReadOnlyList<TechDebtItem> Items { get; } = items;

    /// <summary>The names of the assemblies that were scanned, including those without debt.</summary>
    public IReadOnlyList<string> Projects { get; } = projects;

    /// <summary>Estimated hours needed to resolve all the debt.</summary>
    public int TotalEstimatedHours => Items.Sum(item => item.EstimatedResolutionHours);
}
