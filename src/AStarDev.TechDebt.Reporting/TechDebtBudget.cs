namespace AStarDev.TechDebt.Reporting;

/// <summary>The most technical debt allowed. Every limit applies independently: a level or project limit never relaxes the total.</summary>
public sealed class TechDebtBudget
{
    /// <summary>Creates a budget with a total limit across all projects and levels.</summary>
    /// <param name="maxHours">The most hours allowed in total.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxHours"/> is negative.</exception>
    public TechDebtBudget(int maxHours)
    {
        if (maxHours < 0) throw new ArgumentOutOfRangeException(nameof(maxHours), maxHours, "The limit cannot be negative.");

        MaxHours = maxHours;
    }

    /// <summary>The most hours allowed in total.</summary>
    public int MaxHours { get; }

    /// <summary>Optional limits for single levels, each across all projects.</summary>
    public IDictionary<PainPoint, int> PerLevel { get; } = new Dictionary<PainPoint, int>();

    /// <summary>Optional limits for single projects, each across all levels. The key is the assembly name, ignoring case.</summary>
    /// <remarks>A name that matches no scanned debt counts as zero hours, so check the spelling.</remarks>
    public IDictionary<string, int> PerProject { get; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Compares a report with every limit.</summary>
    /// <param name="report">The report to check.</param>
    /// <returns>The limits that were exceeded; empty when the report is within budget.</returns>
    public IReadOnlyList<TechDebtBreach> Check(TechDebtReport report)
    {
        var breaches = new List<TechDebtBreach>();
        AddIfExceeded("Total", MaxHours, _ => true);

        foreach (var limit in PerLevel) AddIfExceeded($"Level {limit.Key}", limit.Value, item => item.PainPoint == limit.Key);

        foreach (var limit in PerProject)
            AddIfExceeded($"Project {limit.Key}", limit.Value, item => string.Equals(item.Project, limit.Key, StringComparison.OrdinalIgnoreCase));

        return breaches;

        void AddIfExceeded(string scope, int limitHours, Func<TechDebtItem, bool> isInScope)
        {
            var actualHours = report.Items.Where(isInScope).Sum(item => item.EstimatedResolutionHours);
            if (actualHours > limitHours) breaches.Add(new TechDebtBreach(scope, limitHours, actualHours));
        }
    }
}
