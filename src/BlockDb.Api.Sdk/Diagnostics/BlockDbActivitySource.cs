using System.Diagnostics;
using System.Reflection;

namespace BlockDb.Api.Sdk.Diagnostics;

/// <summary>
/// Provides the shared <see cref="System.Diagnostics.ActivitySource"/> used to emit
/// distributed-tracing spans for all BlockDB SDK operations.
/// </summary>
/// <remarks>
/// No OpenTelemetry NuGet package is required — this uses only the BCL
/// <see cref="System.Diagnostics.ActivitySource"/> API.
/// <para>
/// Consumers opt in by adding the source name to their tracer provider:
/// <code>
/// builder.AddSource(BlockDbActivitySource.Name);
/// </code>
/// </para>
/// </remarks>
public static class BlockDbActivitySource
{
    private static readonly string _version =
        typeof(BlockDbActivitySource).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
            ?? "1.0.0";

    /// <summary>The activity source name used to identify BlockDB SDK spans.</summary>
    public const string Name = "BlockDb.Api.Sdk";

    /// <summary>The single shared <see cref="ActivitySource"/> instance for the SDK.</summary>
    public static readonly ActivitySource Source = new(Name, _version);
}
