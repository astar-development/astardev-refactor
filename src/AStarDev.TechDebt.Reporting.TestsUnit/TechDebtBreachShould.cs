namespace AStarDev.TechDebt.Reporting.TestsUnit;

public class TechDebtBreachShould
{
    [Fact]
    public void describe_the_limit_and_each_item()
    {
        var breach = new TechDebtBreach("Total", 10, 21,
        [
            new TechDebtItem("App", "App.Repository", PainPoint.High, 16, "Replace legacy repository"),
            new TechDebtItem("App", "App.Page", PainPoint.Low, 5, null)
        ]);

        Assert.Equal(
            "Total: 21h exceeds the 10h limit (16h App.Repository: Replace legacy repository; 5h App.Page)",
            breach.ToString());
    }

    [Fact]
    public void describe_only_the_first_five_items()
    {
        var items = Enumerable.Range(1, 7).Select(number => new TechDebtItem("App", $"App.Type{number}", PainPoint.Low, 1, null));

        var description = new TechDebtBreach("Total", 0, 7, [.. items]).ToString();

        Assert.EndsWith("1h App.Type5; and 2 more)", description, StringComparison.Ordinal);
    }
}
