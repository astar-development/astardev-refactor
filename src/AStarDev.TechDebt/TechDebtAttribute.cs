namespace AStarDev.TechDebt;

/// <summary>Marks code as technical debt, with an estimate of the effort needed to resolve it.</summary>
[AttributeUsage(
    AttributeTargets.Assembly | AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface | AttributeTargets.Enum
    | AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property,
    AllowMultiple = true,
    Inherited = false)]
public sealed class TechDebtAttribute : Attribute
{
    // The setters are not init-only, so that C# 8 and earlier can use the attribute.

    /// <summary>How much pain the debt causes. Defaults to <see cref="PainPoint.Medium"/>.</summary>
    public PainPoint PainPoint { get; set; } = PainPoint.Medium;

    /// <summary>Estimated hours needed to resolve the debt. Defaults to 5.</summary>
    public int EstimatedResolutionHours { get; set; } = 5;

    /// <summary>What needs to change, and why.</summary>
    public string? Description { get; set; }
}
