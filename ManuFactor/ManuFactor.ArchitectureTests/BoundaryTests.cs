using System.Reflection;
using NetArchTest.Rules;

namespace ManuFactor.ArchitectureTests;

/// <summary>
/// The fitness-function suite (Testing Port). These tests are the mechanical
/// enforcement of boundaries that project references alone cannot express -
/// the reason namespace-per-Component (single Components project) is safe at all.
/// </summary>
public class BoundaryTests
{
    private static readonly Assembly Contracts = typeof(Contracts.Kernel.IComponentModule).Assembly;
    private static readonly Assembly Adapters = typeof(Adapters.Handlers.Storage.StoreDocumentHandler).Assembly;
    private static readonly Assembly Components = typeof(Components.LtvForms.LtvFormsModule).Assembly;
    private static readonly Assembly WebApp = typeof(WebApp.Program).Assembly;

    private static readonly string[] ComponentNames =
    [
        "LtvForms", "Afal", "OperationalReporting", "ParameterProcessChange", "Capa",
        "Training", "Workforce", "AssetManagement", "InspectionsCalibration",
        "Risk", "Environmental", "KilnDrying", "ProjectTracking",
    ];

    [Fact]
    public void Contracts_depends_on_no_other_manufactor_assembly()
    {
        var result = Types.InAssembly(Contracts)
            .Should()
            .NotHaveDependencyOnAny("ManuFactor.Adapters", "ManuFactor.Components", "ManuFactor.WebApp",
                "ManuFactor.CronEtl", "ManuFactor.CronJobs")
            .GetResult();

        Assert.True(result.IsSuccessful, Failing(result));
    }

    [Fact]
    public void Components_never_touch_Adapters_or_wrappers()
    {
        // The wrapper law (rev 78): a Component reaches a driver only via
        // dispatch to a Port handler - never by referencing Adapters directly.
        var result = Types.InAssembly(Components)
            .Should()
            .NotHaveDependencyOn("ManuFactor.Adapters")
            .GetResult();

        Assert.True(result.IsSuccessful, Failing(result));
    }

    [Fact]
    public void Components_never_reference_each_other()
    {
        // Cross-Component bypass check: LtvForms may not call Capa's internals, etc.
        foreach (var component in ComponentNames)
        {
            var others = ComponentNames
                .Where(c => c != component)
                .Select(c => $"ManuFactor.Components.{c}")
                .ToArray();

            var result = Types.InAssembly(Components)
                .That().ResideInNamespaceStartingWith($"ManuFactor.Components.{component}")
                .Should().NotHaveDependencyOnAny(others)
                .GetResult();

            Assert.True(result.IsSuccessful, $"{component}: {Failing(result)}");
        }
    }

    [Fact]
    public void Component_domain_layers_depend_only_inward()
    {
        // Dependency Rule (ADR-002) at folder/namespace grain: Domain sees no
        // Application/Infrastructure, no Adapters, no UI.
        foreach (var component in ComponentNames)
        {
            var result = Types.InAssembly(Components)
                .That().ResideInNamespaceStartingWith($"ManuFactor.Components.{component}.Domain")
                .Should().NotHaveDependencyOnAny(
                    $"ManuFactor.Components.{component}.Application",
                    $"ManuFactor.Components.{component}.Infrastructure",
                    "ManuFactor.Adapters", "ManuFactor.WebApp")
                .GetResult();

            Assert.True(result.IsSuccessful, $"{component}: {Failing(result)}");
        }
    }

    [Fact]
    public void WebApp_is_binding_only()
    {
        // Mark's binding-only rule (session 025): UI constructs Commands/Queries and
        // renders results. It may see Contracts and the module registration surface,
        // never a Component's internals.
        var forbidden = ComponentNames
            .SelectMany(c => new[]
            {
                $"ManuFactor.Components.{c}.Domain",
                $"ManuFactor.Components.{c}.Application",
                $"ManuFactor.Components.{c}.Infrastructure",
            })
            .Concat(["ManuFactor.Adapters.Wrappers"])
            .ToArray();

        var result = Types.InAssembly(WebApp)
            .Should()
            .NotHaveDependencyOnAny(forbidden)
            .GetResult();

        Assert.True(result.IsSuccessful, Failing(result));
    }

    private static string Failing(TestResult result) =>
        result.IsSuccessful
            ? string.Empty
            : "Violations: " + string.Join(", ", result.FailingTypes?.Select(t => t.FullName) ?? []);
}
