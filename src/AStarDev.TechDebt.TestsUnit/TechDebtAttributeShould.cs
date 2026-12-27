namespace AStarDev.TechDebt.TestsUnit;

public class TechDebtAttributeShould
{
    [Fact]
    public void default_to_medium_pain_and_five_hours()
    {
        var attribute = new TechDebtAttribute();

        Assert.Equal(PainPoint.Medium, attribute.PainPoint);
        Assert.Equal(5, attribute.EstimatedResolutionHours);
        Assert.Null(attribute.Description);
    }
}
