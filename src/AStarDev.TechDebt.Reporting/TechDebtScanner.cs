using System.Reflection;

namespace AStarDev.TechDebt.Reporting;

/// <summary>Finds code marked with <see cref="TechDebtAttribute"/>.</summary>
public static class TechDebtScanner
{
    private const BindingFlags DeclaredMembers =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    private static readonly string AttributeAssemblyName = typeof(TechDebtAttribute).Assembly.GetName().Name;

    private static readonly TechDebtAttribute Defaults = new();

    /// <summary>Scans the given assemblies.</summary>
    /// <param name="assemblies">The assemblies to scan. Duplicates are scanned once.</param>
    /// <returns>The debt that was found.</returns>
    /// <exception cref="InvalidOperationException">An annotation has negative estimated hours.</exception>
    public static TechDebtReport Scan(params Assembly[] assemblies)
        => new([.. assemblies.Distinct().SelectMany(ScanAssembly)], GetNames(assemblies));

    /// <summary>Scans every assembly in a directory that uses <see cref="TechDebtAttribute"/>. Subdirectories are not searched.</summary>
    /// <remarks>
    /// In a test, pass <c>AppContext.BaseDirectory</c> to scan every project that the test project references, directly or indirectly.
    /// Projects that it does not reference are not in that directory, so they are not scanned.
    /// </remarks>
    /// <param name="directory">The directory to search.</param>
    /// <returns>The debt that was found.</returns>
    /// <exception cref="InvalidOperationException">An annotation has negative estimated hours.</exception>
    public static TechDebtReport ScanDirectory(string directory)
    {
        var assemblies = Directory.EnumerateFiles(directory, "*.dll").Where(IsDotNetAssembly).Select(Assembly.LoadFrom).ToList();

        return new TechDebtReport(Scan([.. assemblies.Where(UsesTechDebt)]).Items, GetNames(assemblies));
    }

    private static IReadOnlyList<string> GetNames(IEnumerable<Assembly> assemblies)
        => [.. assemblies.Select(assembly => assembly.GetName().Name).Distinct()];

    private static bool IsDotNetAssembly(string path)
    {
        try
        {
            AssemblyName.GetAssemblyName(path);
            return true;
        }
        catch (BadImageFormatException)
        {
            return false;
        }
    }

    private static bool UsesTechDebt(Assembly assembly)
        => assembly.GetReferencedAssemblies().Any(reference => reference.Name == AttributeAssemblyName);

    private static IEnumerable<TechDebtItem> ScanAssembly(Assembly assembly)
    {
        var project = assembly.GetName().Name;

        return ReadItems(project, project, assembly.GetCustomAttributesData())
            .Concat(assembly.GetTypes().SelectMany(type => ScanType(project, type)));
    }

    private static IEnumerable<TechDebtItem> ScanType(string project, Type type)
        => ReadItems(project, type.FullName, type.GetCustomAttributesData())
            .Concat(type.GetMembers(DeclaredMembers)
                .Where(member => member is not Type) // Assembly.GetTypes already returns nested types.
                .SelectMany(member => ReadItems(project, $"{type.FullName}.{member.Name}", member.GetCustomAttributesData())));

    // Reads metadata by name and never creates the attribute, so assemblies from a MetadataLoadContext can be scanned too.
    private static IEnumerable<TechDebtItem> ReadItems(string project, string member, IEnumerable<CustomAttributeData> attributes)
        => attributes
            .Where(attribute => attribute.AttributeType.FullName == typeof(TechDebtAttribute).FullName)
            .Select(attribute => ReadItem(project, member, attribute));

    private static TechDebtItem ReadItem(string project, string member, CustomAttributeData attribute)
    {
        var hours = Read(nameof(TechDebtAttribute.EstimatedResolutionHours), Defaults.EstimatedResolutionHours);
        if (hours < 0) throw new InvalidOperationException($"{member} in {project} has negative estimated hours ({hours}).");

        return new TechDebtItem(
            project,
            member,
            (PainPoint)Read(nameof(TechDebtAttribute.PainPoint), (int)Defaults.PainPoint),
            hours,
            Read(nameof(TechDebtAttribute.Description), Defaults.Description));

        // Metadata holds only the values that were set in code.
        T Read<T>(string name, T defaultValue)
            => attribute.NamedArguments.Where(argument => argument.MemberName == name)
                .Select(argument => (T)argument.TypedValue.Value).DefaultIfEmpty(defaultValue).First();
    }
}
