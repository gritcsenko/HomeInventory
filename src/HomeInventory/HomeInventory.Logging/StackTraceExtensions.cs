using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace HomeInventory.Logging;

internal static class StackTraceExtensions
{
    /// <summary>
    /// Shows the methods from the source code where .NET shows the state machines that the compiler generates for them.
    /// </summary>
    public static string ToStringWithOriginalMethods(this StackTrace stackTrace) =>
        stackTrace.GetFrames()
            .SelectMany(static frame => frame.GetStateMachine())
            .Aggregate(stackTrace.ToString(), ShowOriginalMethod);

    private static Optional<Type> GetStateMachine(this StackFrame frame) =>
        frame.GetMethod().NoneIfNull()
            .Where(static method => method.Name == nameof(IAsyncStateMachine.MoveNext))
            .SelectMany(static method => method.DeclaringType.NoneIfNull());

    private static string ShowOriginalMethod(string text, Type stateMachine) =>
        stateMachine.FullName.NoneIfNull()
            .Select(static name => name.Replace('+', '.'))
            .SelectMany(
                _ => stateMachine.GetOriginalMethod(),
                (name, method) => text.Replace($"{name}.MoveNext()", name[..^stateMachine.Name.Length] + method.Format(), StringComparison.Ordinal))
            .Or(text);

    [SuppressMessage("Major Code Smell", "S3011:Reflection should not be used to increase accessibility of classes, methods, or fields", Justification = "Reads the signature only")]
    private static Optional<MethodInfo> GetOriginalMethod(this Type stateMachine) =>
        stateMachine.DeclaringType.NoneIfNull()
            .SelectMany(type => type
                .GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(method => method.GetCustomAttribute<StateMachineAttribute>()?.StateMachineType == stateMachine)
                .ToOptional());

    private static string Format(this MethodInfo method)
    {
        var parameters = method.GetParameters().Select(static parameter => $"{parameter.ParameterType.Name} {parameter.Name}");
        var typeParameters = method.IsGenericMethod
            ? $"[{string.Join(',', method.GetGenericArguments().Select(static type => type.Name))}]"
            : string.Empty;
        var iteratorSuffix = method.IsDefined(typeof(AsyncStateMachineAttribute))
            ? string.Empty
            : "+MoveNext()";
        return $"{method.Name}{typeParameters}({string.Join(", ", parameters)}){iteratorSuffix}";
    }
}
