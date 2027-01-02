using System.Globalization;
using System.Text.RegularExpressions;

namespace HomeInventory.Scripts.Reports;

/// <summary>The log of a job. Each entry starts with the time when it was written and can have several lines.</summary>
public sealed partial class JobLog(IEnumerable<string> lines)
{
    private const string _error = "##[error]";

    private readonly IEnumerable<string> _lines = lines;

    /// <summary>Reads the output of a failed step, without its command.</summary>
    public StepOutput ReadOutput(JobStep step) => new([.. FindLines(step)]);

    private IEnumerable<string> FindLines(JobStep step)
    {
        var lines = FindLinesByTime(step).TakeWhile(static line => line != "Post job cleanup.").ToArray();
        var end = Array.FindLastIndex(lines, static line => line.StartsWith(_error, StringComparison.Ordinal)) switch
        {
            < 0 => lines.Length,
            var error => error + 1,
        };
        var output = lines[..end];
        var command = Array.FindLastIndex(output, static line => line.StartsWith("##[group]Run ", StringComparison.Ordinal));
        return
            from line in command < 0 ? output : output.Skip(command).SkipWhile(static line => line != "##[endgroup]").Skip(1)
            select line.Replace(_error, "Error: ", StringComparison.Ordinal);
    }

    // GitHub gives the time of a step without fractions of a second, so other steps can have lines in the same second.
    private IEnumerable<string> FindLinesByTime(JobStep step) =>
        from line in ReadLines()
        where line.Time >= step.StartedAt && line.Time < step.CompletedAt?.AddSeconds(1)
        select ColorCode.Replace(line.Text, "");

    private IEnumerable<(DateTimeOffset Time, string Text)> ReadLines()
    {
        var time = DateTimeOffset.MinValue;
        foreach (var line in _lines)
        {
            var start = EntryStart.Match(line);
            if (start.Success)
            {
                time = DateTimeOffset.Parse(start.Groups["time"].ValueSpan, CultureInfo.InvariantCulture);
            }

            yield return (time, line[start.Length..]);
        }
    }

    [GeneratedRegex(@"^(?<time>\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d+Z) ", RegexOptions.ExplicitCapture)]
    private static partial Regex EntryStart { get; }

    [GeneratedRegex(@"\e\[[\d;]*m")]
    private static partial Regex ColorCode { get; }
}
