using HomeInventory.Logging;
using Serilog;
using Serilog.Core;
using Serilog.Events;

namespace HomeInventory.Tests.Logging;

[UnitTest]
public sealed class ReadableStackTraceEnricherTests
{
    [Fact]
    public void Logger_Should_MakeStackTraceReadable()
    {
        using var sut = CreateSut();
        var exception = StackTraceSubject.Catch(StackTraceSubject.Lambda);
        var expected = ReadableStackTrace.Format(exception);

        sut.Error(exception, "Message");

        exception.StackTrace.Should().Be(expected);
    }

    [Fact]
    public void Logger_Should_KeepEmptyStackTrace_When_ExceptionWasNotThrown()
    {
        using var sut = CreateSut();
        var exception = new InvalidOperationException();

        sut.Error(exception, "Message");

        exception.StackTrace.Should().BeNull();
    }

    [Fact]
    public void Enrich_Should_IgnoreEventWithoutException()
    {
        var sut = new ReadableStackTraceEnricher();
        var logEvent = new LogEvent(TimeProvider.System.GetLocalNow(), LogEventLevel.Information, exception: null, MessageTemplate.Empty, []);

        var act = () => sut.Enrich(logEvent, Substitute.For<ILogEventPropertyFactory>());

        act.Should().NotThrow();
    }

    [Fact]
    public void Logger_Should_MakeStackTraceOfInnerExceptionReadable()
    {
        using var sut = CreateSut();
        var inner = StackTraceSubject.Catch(StackTraceSubject.Lambda);
        var expected = ReadableStackTrace.Format(inner);

        sut.Error(new InvalidOperationException("Outer", inner), "Message");

        inner.StackTrace.Should().Be(expected);
    }

    [Fact]
    public void Logger_Should_MakeStackTracesOfAllAggregatedExceptionsReadable()
    {
        using var sut = CreateSut();
        var first = StackTraceSubject.Catch(StackTraceSubject.Lambda);
        var second = StackTraceSubject.Catch(StackTraceSubject.LocalFunction);
        string[] expected = [ReadableStackTrace.Format(first), ReadableStackTrace.Format(second)];

        sut.Error(new AggregateException(first, second), "Message");

        new[] { first.StackTrace, second.StackTrace }.Should().Equal(expected);
    }

    [Fact]
    public void Logger_Should_ShowLaterCalls_When_ExceptionIsRethrownAndLoggedAgain()
    {
        using var sut = CreateSut();
        var exception = StackTraceSubject.Catch(() => LogAndRethrow(sut));

        sut.Error(exception, "Message");

        exception.StackTrace.Should().Contain(nameof(LogAndRethrow)).And.Contain(nameof(StackTraceSubject.Catch));
    }

    private static Logger CreateSut() =>
        new LoggerConfiguration()
            .Enrich.WithReadableStackTraces()
            .CreateLogger();

    private static void LogAndRethrow(Logger logger)
    {
        try
        {
            StackTraceSubject.Lambda();
        }
        catch (InvalidOperationException e)
        {
            logger.Error(e, "Message");
            throw;
        }
    }
}
