using System.Reflection;
using System.Runtime.CompilerServices;
using FluentAssertions;

namespace FpvBattle.Tests.Architecture;

/// <summary>
/// Pins the dependency direction between the backend projects so a refactoring step cannot quietly reverse it.
/// Each stage of the clean architecture refactor tightens these rules.
/// </summary>
public class LayerDependencyTests
{
    private const string Domain = "FpvBattle.Domain";
    private const string Infrastructure = "FpvBattle.Infrastructure";
    private const string Application = "FpvBattle.Application";
    private const string Web = "FpvBattle.Web";
    private const string Mcp = "FpvBattle.Mcp";

    [Theory]
    [InlineData(Domain, Infrastructure)]
    [InlineData(Domain, Application)]
    [InlineData(Domain, Web)]
    [InlineData(Domain, Mcp)]
    [InlineData(Infrastructure, Web)]
    [InlineData(Infrastructure, Mcp)]
    [InlineData(Application, Infrastructure)]
    [InlineData(Application, Web)]
    [InlineData(Application, Mcp)]
    [InlineData(Mcp, Infrastructure)]
    [InlineData(Mcp, Web)]
    public void Project_does_not_reference_outer_project(string project, string outerProject)
    {
        var references = Assembly.Load(project).GetReferencedAssemblies().Select(reference => reference.Name);

        references.Should().NotContain(outerProject, $"{project} must not reference {outerProject}");
    }

    [Theory]
    [InlineData("Telegram.Bot")]
    [InlineData("Discord")]
    [InlineData("SixLabors")]
    [InlineData("Google.Apis")]
    [InlineData("RestSharp")]
    [InlineData("Anthropic")]
    [InlineData("Microsoft.AspNetCore.Mvc")]
    public void Application_does_not_reference_external_sdk(string sdkPrefix)
    {
        var references = Assembly.Load(Application).GetReferencedAssemblies().Select(reference => reference.Name);

        references.Should().NotContain(name => name!.StartsWith(sdkPrefix),
            "external SDKs belong in Infrastructure adapters behind Application ports");
    }

    [Fact]
    public void Domain_has_no_queryable_extensions()
    {
        var queryableExtensions = Assembly.Load(Domain).GetTypes()
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(method => method.IsDefined(typeof(ExtensionAttribute), inherit: false))
            .Where(method => method.GetParameters().FirstOrDefault()?.ParameterType is { IsGenericType: true } receiver
                && receiver.GetGenericTypeDefinition() == typeof(IQueryable<>))
            .Select(method => $"{method.DeclaringType!.Name}.{method.Name}");

        queryableExtensions.Should().BeEmpty("query composition belongs in Application, next to the feature that runs the query");
    }

    [Fact]
    public void Domain_does_not_reference_entity_framework()
    {
        var references = Assembly.Load(Domain).GetReferencedAssemblies().Select(reference => reference.Name);

        references.Should().NotContain(name => name!.StartsWith("Microsoft.EntityFrameworkCore"),
            "domain types must not know how they are stored");
    }
}
