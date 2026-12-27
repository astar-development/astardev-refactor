namespace AStarDev.TechDebt.Reporting;

/// <summary>The technical debt found by a scan.</summary>
/// <param name="items">The debt that was found.</param>
public sealed class TechDebtReport(IReadOnlyList<TechDebtItem> items)
{
    /// <summary>The debt that was found.</summary>
    public IReadOnlyList<TechDebtItem> Items { get; } = items;

    /// <summary>Estimated hours needed to resolve all the debt.</summary>
    public int TotalEstimatedHours => Items.Sum(item => item.EstimatedResolutionHours);
}
