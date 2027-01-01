using System.Runtime.CompilerServices;
using Serilog.Core;
using Serilog.Events;

namespace HomeInventory.Logging;

internal sealed class ReadableStackTraceEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory) =>
        logEvent.Exception.NoneIfNull().IfSome(MakeReadable);

    private static void MakeReadable(Exception exception)
    {
        if (exception.StackTrace is not null)
        {
            StackTraceText(exception) = ReadableStackTrace.Format(exception);
        }

        InnerExceptions(exception).ForEach(MakeReadable);
    }

    private static IEnumerable<Exception> InnerExceptions(Exception exception) =>
        exception is AggregateException aggregate
            ? aggregate.InnerExceptions
            : exception.InnerException.NoneIfNull();

    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_stackTraceString")]
    private static extern ref string? StackTraceText(Exception exception);
}
