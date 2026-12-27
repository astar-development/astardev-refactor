namespace AStarDev.TechDebt.Reporting;

/// <summary>A budget limit that was exceeded.</summary>
/// <param name="scope">What the limit covers.</param>
/// <param name="limitHours">The most hours allowed.</param>
/// <param name="actualHours">The hours found.</param>
/// <param name="items">The debt that counts towards the limit, largest first.</param>
public sealed class TechDebtBreach(string scope, int limitHours, int actualHours, IReadOnlyList<TechDebtItem> items)
{
    private const int MaxDescribedItems = 5;

    /// <summary>What the limit covers: the total, one level or one project.</summary>
    public string Scope { get; } = scope;

    /// <summary>The most hours allowed.</summary>
    public int LimitHours { get; } = limitHours;

    /// <summary>The hours found.</summary>
    public int ActualHours { get; } = actualHours;

    /// <summary>The debt that counts towards the limit, largest first.</summary>
    public IReadOnlyList<TechDebtItem> Items { get; } = items;

    /// <summary>Describes the limit and the first five items.</summary>
    public override string ToString()
    {
        var details = string.Join("; ", Items.Take(MaxDescribedItems).Select(Describe));
        var more = Items.Count > MaxDescribedItems ? $"; and {Items.Count - MaxDescribedItems} more" : "";

        return $"{Scope}: {ActualHours}h exceeds the {LimitHours}h limit ({details}{more})";
    }

    private static string Describe(TechDebtItem item)
        => $"{item.EstimatedResolutionHours}h {item.Member}" + (item.Description is null ? "" : $": {item.Description}");
}
