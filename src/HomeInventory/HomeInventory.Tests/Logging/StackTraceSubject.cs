using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace HomeInventory.Tests.Logging;

[SuppressMessage("ReSharper", "ConvertToLocalFunction", Justification = "The tests need lambdas")]
internal sealed class StackTraceSubject(string text) : IStackTraceSubject<int>
{
    private readonly string _text = text;

    public static Exception Catch(Action action)
    {
        try
        {
            action();
        }
        catch (InvalidOperationException e)
        {
            return e;
        }

        throw new ArgumentException("The action has to throw", nameof(action));
    }

    public static async Task<Exception> CatchAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (InvalidOperationException e)
        {
            return e;
        }

        throw new ArgumentException("The action has to throw", nameof(action));
    }

    public static void Ordinary() => throw new InvalidOperationException();

    public static void Lambda()
    {
        Action<int, string> lambda = (number, text) => throw new InvalidOperationException(text + number);
        lambda(1, "text");
    }

    public static void LambdaWithClosure(string text)
    {
        Action lambda = () => throw new InvalidOperationException(text);
        lambda();
    }

    public void LambdaWithInstance()
    {
        Action lambda = () => throw new InvalidOperationException(_text);
        lambda();
    }

    public static async Task AsyncLambda()
    {
        Func<string, Task> lambda = async text =>
        {
            await Task.Yield();
            throw new InvalidOperationException(text);
        };
        await lambda("text");
    }

    public static async Task GenericAsyncLambda<T>()
    {
        var lambda = async () =>
        {
            await Task.Yield();
            throw new InvalidOperationException(typeof(T).Name);
        };
        await lambda();
    }

    public static void LocalFunction()
    {
        Throw(1);

        static void Throw(int number) => throw new InvalidOperationException(number.ToString(CultureInfo.InvariantCulture));
    }

    public static void LocalFunctionWithClosure(string text)
    {
        Throw();

        void Throw() => throw new InvalidOperationException(text);
    }

    public static void LocalFunctionWithClosures<T>(T value)
    {
        foreach (var item in new[] { value })
        {
            Throw(1);

            void Throw(int number) => throw new InvalidOperationException($"{value}{item}{number}");
        }
    }

    public static async Task AsyncLocalFunction(string text)
    {
        await ThrowAsync();

        async Task ThrowAsync()
        {
            await Task.Yield();
            throw new InvalidOperationException(text);
        }
    }

    public static async Task GenericAsyncLocalFunction(string text)
    {
        await ThrowAsync<int>();

        async Task ThrowAsync<T>()
        {
            await Task.Yield();
            throw new InvalidOperationException(text + typeof(T).Name);
        }
    }

    public static void FileLocalType() => FileLocalSubject.Throw();

    void IStackTraceSubject<int>.Lambda(int value)
    {
        Action lambda = () => throw new InvalidOperationException(_text + value);
        lambda();
    }

    public static void NestedLambda()
    {
        var lambda = static () =>
        {
            Throw();

            static void Throw() => throw new InvalidOperationException();
        };
        lambda();
    }
}

file static class FileLocalSubject
{
    public static void Throw() => throw new InvalidOperationException();
}
