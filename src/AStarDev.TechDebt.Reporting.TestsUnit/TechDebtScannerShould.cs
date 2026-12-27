using System.Reflection;
using System.Reflection.Emit;
using AStarDev.SampleProject;

namespace AStarDev.TechDebt.Reporting.TestsUnit;

public class TechDebtScannerShould
{
    private const string SampleProjectName = "AStarDev.SampleProject";

    [Fact]
    public void report_every_detail_of_an_annotated_member()
    {
        var report = TechDebtScanner.Scan(typeof(Class1).Assembly);

        var item = Assert.Single(report.Items);
        Assert.Equal(SampleProjectName, item.Project);
        Assert.Equal("AStarDev.SampleProject.Class1.SomeDummyRepositoryMethod", item.Member);
        Assert.Equal(PainPoint.High, item.PainPoint);
        Assert.Equal(16, item.EstimatedResolutionHours);
        Assert.Equal("Replace legacy repository", item.Description);
        Assert.Equal(16, report.TotalEstimatedHours);
    }

    [Fact]
    public void find_every_supported_target_exactly_once()
    {
        var report = TechDebtScanner.Scan(typeof(AnnotatedClass).Assembly);

        string[] expected =
        [
            "assembly", "base class", "base method", "class", "constructor", "enum", "interface",
            "method, first", "method, second", "nested class", "property", "static constructor", "struct"
        ];
        Assert.Equal(expected, report.Items.Select(item => item.Description).OfType<string>().Order(StringComparer.Ordinal));
    }

    [Fact]
    public void apply_the_attribute_defaults_when_no_values_are_given()
    {
        var report = TechDebtScanner.Scan(typeof(AnnotatedWithDefaults).Assembly);

        var item = Assert.Single(report.Items, item => item.Member.EndsWith(nameof(AnnotatedWithDefaults), StringComparison.Ordinal));
        Assert.Equal(PainPoint.Medium, item.PainPoint);
        Assert.Equal(5, item.EstimatedResolutionHours);
    }

    [Fact]
    public void count_an_assembly_once_when_it_is_passed_twice()
    {
        var assembly = typeof(Class1).Assembly;

        Assert.Equal(16, TechDebtScanner.Scan(assembly, assembly).TotalEstimatedHours);
    }

    [Fact]
    public void report_nothing_for_an_assembly_without_annotations()
        => Assert.Empty(TechDebtScanner.Scan(typeof(TechDebtScanner).Assembly).Items);

    [Fact]
    public void reject_negative_hours_because_they_would_hide_other_debt()
    {
        var assembly = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName("Negative"), AssemblyBuilderAccess.Run);
        var type = assembly.DefineDynamicModule("Negative").DefineType("Offender");
        var attribute = typeof(TechDebtAttribute);
        type.SetCustomAttribute(new CustomAttributeBuilder(
            attribute.GetConstructor(Type.EmptyTypes)!, [],
            [attribute.GetProperty(nameof(TechDebtAttribute.EstimatedResolutionHours))!], [-1]));
        type.CreateType();

        var exception = Assert.Throws<InvalidOperationException>(() => TechDebtScanner.Scan(assembly));

        Assert.Contains("Offender", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void find_annotated_projects_in_a_directory()
    {
        var report = TechDebtScanner.ScanDirectory(AppContext.BaseDirectory);

        Assert.Equal(
            [SampleProjectName, "AStarDev.TechDebt.Reporting.TestsUnit"],
            report.Items.Select(item => item.Project).Distinct().Order(StringComparer.Ordinal));
    }

    [Fact]
    public void record_scanned_projects_even_when_they_have_no_debt()
    {
        Assert.Equal([SampleProjectName], TechDebtScanner.Scan(typeof(Class1).Assembly).Projects);
        Assert.Contains("AStarDev.TechDebt.Reporting", TechDebtScanner.ScanDirectory(AppContext.BaseDirectory).Projects);
    }

    [Fact]
    public void skip_files_in_a_directory_that_are_not_dotnet_assemblies()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            File.WriteAllText(Path.Combine(directory.FullName, "native.dll"), "not an assembly");

            Assert.Empty(TechDebtScanner.ScanDirectory(directory.FullName).Items);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
