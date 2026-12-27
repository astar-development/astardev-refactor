namespace AStarDev.TechDebt.Reporting;

/// <summary>A budget limit that was exceeded.</summary>
/// <param name="scope">What the limit covers.</param>
/// <param name="limitHours">The most hours allowed.</param>
/// <param name="actualHours">The hours found.</param>
public sealed class TechDebtBreach(string scope, int limitHours, int actualHours)
{
    /// <summary>What the limit covers: the total, one level or one project.</summary>
    public string Scope { get; } = scope;

    /// <summary>The most hours allowed.</summary>
    public int LimitHours { get; } = limitHours;

    /// <summary>The hours found.</summary>
    public int ActualHours { get; } = actualHours;

    /// <inheritdoc />
    public override string ToString() => $"{Scope}: {ActualHours}h exceeds the {LimitHours}h limit";
}
