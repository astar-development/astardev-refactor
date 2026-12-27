namespace AStarDev.TechDebt.Reporting.TestsUnit;

public class TechDebtBudgetShould
{
    private static readonly TechDebtReport Report = new(
    [
        new TechDebtItem("App.Web", "App.Web.Page", PainPoint.Low, 10, null),
        new TechDebtItem("App.Data", "App.Data.Repository", PainPoint.Critical, 20, null),
        new TechDebtItem("App.Data", "App.Data.Context", PainPoint.Low, 10, "Split by aggregate")
    ],
    ["App.Web", "App.Data", "App.Clean"]);

    [Fact]
    public void pass_when_the_total_equals_the_limit()
        => Assert.Empty(new TechDebtBudget(40).Check(Report));

    [Fact]
    public void fail_when_all_projects_and_levels_together_exceed_the_limit()
    {
        var breach = Assert.Single(new TechDebtBudget(39).Check(Report));

        AssertBreach("Total", 39, 40, breach);
    }

    [Fact]
    public void apply_a_level_limit_across_all_projects()
    {
        var budget = new TechDebtBudget(40) { PerLevel = { [PainPoint.Low] = 19, [PainPoint.Critical] = 20 } };

        var breach = Assert.Single(budget.Check(Report));

        AssertBreach("Level Low", 19, 20, breach);
    }

    [Fact]
    public void apply_a_project_limit_across_all_levels_ignoring_name_case()
    {
        var budget = new TechDebtBudget(40) { PerProject = { ["app.data"] = 29, ["App.Web"] = 10 } };

        var breach = Assert.Single(budget.Check(Report));

        AssertBreach("Project app.data", 29, 30, breach);
    }

    [Fact]
    public void keep_the_overall_limit_when_a_larger_project_limit_is_set()
    {
        var budget = new TechDebtBudget(39) { PerProject = { ["App.Data"] = 100 } };

        Assert.Equal("Total", Assert.Single(budget.Check(Report)).Scope);
    }

    [Fact]
    public void report_every_breach()
    {
        var budget = new TechDebtBudget(0) { PerLevel = { [PainPoint.Critical] = 0 }, PerProject = { ["App.Web"] = 0 } };

        Assert.Equal(["Total", "Level Critical", "Project App.Web"], budget.Check(Report).Select(breach => breach.Scope));
    }

    [Fact]
    public void list_only_the_debt_in_scope_largest_first()
    {
        var budget = new TechDebtBudget(40) { PerProject = { ["App.Data"] = 0 } };

        var breach = Assert.Single(budget.Check(Report));

        Assert.Equal(["App.Data.Repository", "App.Data.Context"], breach.Items.Select(item => item.Member));
    }

    [Fact]
    public void reject_limits_for_projects_that_were_not_scanned()
    {
        var budget = new TechDebtBudget(40) { PerProject = { ["App.Dtaa"] = 10, ["App.Web"] = 10, ["App.Wbe"] = 10 } };

        var exception = Assert.Throws<InvalidOperationException>(() => budget.Check(Report));

        Assert.Contains("App.Dtaa, App.Wbe", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void accept_a_limit_for_a_scanned_project_without_debt()
        => Assert.Empty(new TechDebtBudget(40) { PerProject = { ["app.clean"] = 0 } }.Check(Report));

    [Fact]
    public void reject_a_negative_limit()
        => Assert.Throws<ArgumentOutOfRangeException>(() => new TechDebtBudget(-1));

    private static void AssertBreach(string scope, int limitHours, int actualHours, TechDebtBreach breach)
    {
        Assert.Equal(scope, breach.Scope);
        Assert.Equal(limitHours, breach.LimitHours);
        Assert.Equal(actualHours, breach.ActualHours);
    }
}
