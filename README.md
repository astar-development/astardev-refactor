# AStarDev.TechDebt

Record technical debt next to the code it affects, and fail a test when the total goes over budget.

| Package | Use it in |
|---|---|
| `AStarDev.TechDebt` | Projects that contain debt to mark |
| `AStarDev.TechDebt.Reporting` | The test project that checks the budget |

Both target .NET Standard 2.0.

## Mark the debt

```csharp
using AStarDev.TechDebt;

[TechDebt(PainPoint = PainPoint.High, EstimatedResolutionHours = 16, Description = "Replace legacy repository")]
public class OrderRepository;
```

Every value is optional. The defaults are `PainPoint.Medium` and 5 hours. The attribute can go on assemblies, classes, structs, interfaces, enums, constructors, methods and properties, more than once if needed.

## Check the budget

```csharp
using AStarDev.TechDebt;
using AStarDev.TechDebt.Reporting;

[Fact]
public void Tech_debt_stays_within_budget()
{
    var report = TechDebtScanner.ScanDirectory(AppContext.BaseDirectory);

    var budget = new TechDebtBudget(maxHours: 40)
    {
        PerLevel = { [PainPoint.Critical] = 0 },
        PerProject = { ["MyApp.Data"] = 10 }
    };

    Assert.Empty(budget.Check(report));
}
```

- `maxHours` covers all levels in all scanned projects.
- `PerLevel` and `PerProject` are optional extra limits. They never relax `maxHours`.
- `PerProject` uses assembly names. `Check` throws if a name was not scanned, so a misspelt name cannot hide.
- A failure names the five largest items behind each breach. `TechDebtBreach.Items` has them all.
- **Only projects that the test project references, directly or indirectly, are scanned.** Others are not in its output directory.

To scan specific assemblies instead, use `TechDebtScanner.Scan(typeof(OrderRepository).Assembly)`.

## Build and test

Requires the .NET 11 SDK.

```bash
dotnet build
dotnet test
```
