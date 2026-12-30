using System.Diagnostics;
using System.Text.RegularExpressions;

namespace HomeInventory.Logging;

/// <summary>
/// Formats a stack trace as .NET does, but with the names from the source code instead of the names that the compiler generates.
/// </summary>
internal static partial class ReadableStackTrace
{
    private const string _closure = @"(?:<>c(?:__(?:DisplayClass\d+_)?\d+)?(?:`\d+)?\.)?";
    private const string _ordinal = @"\d+(?:_\d+)?";

    private static readonly IEnumerable<(Regex Generated, string Readable)> _names =
    [
        (AsyncLambda, "${method}+(?) => { }"),
        (Lambda, "${method}+(${parameters}) => { }"),
        (AsyncLocalFunction, "${method}+${function}(?)"),
        (LocalFunction, "${method}+${function}"),
        (ClosureParameter, string.Empty),
        (FileLocalPrefix, string.Empty),
    ];

    [GeneratedRegex(_closure + "<<(?<method>.+?)>b__" + _ordinal + @">d\.MoveNext\(\)")]
    private static partial Regex AsyncLambda { get; }

    [GeneratedRegex(_closure + "<(?<method>.+?)>b__" + _ordinal + @"\((?<parameters>.*?)\)")]
    private static partial Regex Lambda { get; }

    [GeneratedRegex(_closure + @"<<(?<method>.+?)>g__(?<function>\w+)\|" + _ordinal + @">d(?:`\d+)?\.MoveNext\(\)")]
    private static partial Regex AsyncLocalFunction { get; }

    [GeneratedRegex(_closure + @"<(?<method>.+?)>g__(?<function>\w+)\|" + _ordinal)]
    private static partial Regex LocalFunction { get; }

    [GeneratedRegex(@"(?:, )?<>c__DisplayClass\d+_\d+(?:`\d+)?&")]
    private static partial Regex ClosureParameter { get; }

    [GeneratedRegex(@"<\w+>F[0-9A-F]{64}__")]
    private static partial Regex FileLocalPrefix { get; }

    public static string Format(Exception exception)
    {
        var stackTrace = new StackTrace(exception, fNeedFileInfo: true).ToString().TrimEnd();
        return _names.Aggregate(stackTrace, static (text, name) => name.Generated.Replace(text, name.Readable));
    }
}
