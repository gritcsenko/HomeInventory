using AwesomeAssertions;
using HomeInventory.Scripts.Reports;
using Xunit;

namespace HomeInventory.Scripts.Tests;

public sealed class JobLogTests
{
    private static readonly DateTimeOffset _time = new(2026, 12, 29, 10, 0, 0, TimeSpan.Zero);

    [Fact]
    public void ReadOutput_Should_FindLinesThatStepWrote()
    {
        var sut = new JobLog([
            "2026-12-29T09:59:59.9999999Z before",
            "2026-12-29T10:00:00.0000000Z first",
            "2026-12-29T10:00:02.9999999Z last",
            "2026-12-29T10:00:03.0000000Z after",
        ]);

        var actual = sut.ReadOutput(Step());

        actual.Lines.Select(static line => line.Text).Should().Equal("first", "last");
    }

    [Fact]
    public void ReadOutput_Should_KeepLineWithoutTimeWithLineBeforeIt()
    {
        var sut = new JobLog([
            "2026-12-29T09:59:59.0000000Z before",
            "other step",
            "2026-12-29T10:00:00.0000000Z first",
            "",
            "same step",
        ]);

        var actual = sut.ReadOutput(Step());

        actual.Lines.Select(static line => line.Text).Should().Equal("first", "", "same step");
    }

    [Fact]
    public void ReadOutput_Should_SkipCommandOfStep()
    {
        var sut = new JobLog([
            "2026-12-29T10:00:00.0000000Z end of the step before",
            "2026-12-29T10:00:00.0000000Z ##[group]Run dotnet test",
            "2026-12-29T10:00:00.0000000Z shell: /usr/bin/bash -e {0}",
            "2026-12-29T10:00:00.0000000Z ##[endgroup]",
            "2026-12-29T10:00:01.0000000Z output",
        ]);

        var actual = sut.ReadOutput(Step());

        actual.Lines.Select(static line => line.Text).Should().Equal("output");
    }

    [Fact]
    public void ReadOutput_Should_EndWithLastError()
    {
        var sut = new JobLog([
            "2026-12-29T10:00:00.0000000Z ##[group]Run dotnet test",
            "2026-12-29T10:00:00.0000000Z ##[endgroup]",
            "2026-12-29T10:00:01.0000000Z output",
            "2026-12-29T10:00:02.0000000Z ##[error]Process completed with exit code 1.",
            "2026-12-29T10:00:02.0000000Z ##[group]Run next",
            "2026-12-29T10:00:02.0000000Z ##[endgroup]",
            "2026-12-29T10:00:02.0000000Z next output",
        ]);

        var actual = sut.ReadOutput(Step());

        actual.Lines.Select(static line => line.Text).Should().Equal("output", "Error: Process completed with exit code 1.");
    }

    [Fact]
    public void ReadOutput_Should_EndBeforeCleanupOfJob()
    {
        var sut = new JobLog([
            "2026-12-29T10:00:01.0000000Z output",
            "2026-12-29T10:00:02.0000000Z Post job cleanup.",
            "2026-12-29T10:00:02.0000000Z [command]/usr/bin/git version",
        ]);

        var actual = sut.ReadOutput(Step());

        actual.Lines.Select(static line => line.Text).Should().Equal("output");
    }

    [Fact]
    public void ReadOutput_Should_RemoveColors()
    {
        var sut = new JobLog(["2026-12-29T10:00:01.0000000Z \e[33mbuild.yml\e[0m\e[90m:\e[0m \e[1;31merror\e[0m"]);

        var actual = sut.ReadOutput(Step());

        actual.Lines.Select(static line => line.Text).Should().Equal("build.yml: error");
    }

    private static JobStep Step() => new("Test", "failure", _time, _time.AddSeconds(2));
}
