using AStarDev.TechDebt;

namespace AStarDev.SampleProject;

public class Class1
{
    [TechDebt(PainPoint = PainPoint.High, EstimatedResolutionHours = 16, Description = "Replace legacy repository")]
    public void SomeDummyRepositoryMethod()
    {
        Console.WriteLine("Not important");
    }
}
