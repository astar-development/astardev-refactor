using AStarDev.TechDebt;

[assembly: TechDebt(EstimatedResolutionHours = 1, Description = "assembly")]

namespace AStarDev.TechDebt.Reporting.TestsUnit;

[TechDebt(EstimatedResolutionHours = 1, Description = "class")]
internal class AnnotatedClass
{
    [TechDebt(EstimatedResolutionHours = 1, Description = "static constructor")]
    static AnnotatedClass() { }

    [TechDebt(EstimatedResolutionHours = 1, Description = "constructor")]
    private AnnotatedClass() { }

    [TechDebt(EstimatedResolutionHours = 1, Description = "property")]
    private int Property { get; set; }

    [TechDebt(EstimatedResolutionHours = 1, Description = "method, first")]
    [TechDebt(EstimatedResolutionHours = 1, Description = "method, second")]
    private protected virtual void Method() { }

    [TechDebt(EstimatedResolutionHours = 1, Description = "nested class")]
    private class Nested;
}

internal class DerivedClass : AnnotatedBase
{
    protected override void Method() { }
}

[TechDebt(EstimatedResolutionHours = 1, Description = "base class")]
internal abstract class AnnotatedBase
{
    [TechDebt(EstimatedResolutionHours = 1, Description = "base method")]
    protected abstract void Method();
}

[TechDebt(EstimatedResolutionHours = 1, Description = "struct")]
internal struct AnnotatedStruct;

[TechDebt(EstimatedResolutionHours = 1, Description = "interface")]
internal interface IAnnotatedInterface;

[TechDebt(EstimatedResolutionHours = 1, Description = "enum")]
internal enum AnnotatedEnum;

[TechDebt]
internal class AnnotatedWithDefaults;
