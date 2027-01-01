using Serilog;
using Serilog.Configuration;

namespace HomeInventory.Logging;

public static class LoggerEnrichmentConfigurationExtensions
{
    /// <summary>
    /// Shows lambdas, local functions and closures in the stack traces of logged exceptions by their names from the source code.
    /// </summary>
    public static LoggerConfiguration WithReadableStackTraces(this LoggerEnrichmentConfiguration enrich) =>
        enrich.With<ReadableStackTraceEnricher>();
}
