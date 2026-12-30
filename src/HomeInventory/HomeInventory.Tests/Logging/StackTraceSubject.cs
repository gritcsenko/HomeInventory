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
        Func<T?, Task> lambda = async value =>
        {
            await Task.Yield();
            throw new InvalidOperationException($"{value}");
        };
        await lambda(default);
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
        await ThrowAsync(1);

        async Task ThrowAsync(int number)
        {
            await Task.Yield();
            throw new InvalidOperationException(text + number);
        }
    }

    public static async Task GenericAsyncLocalFunction(string text)
    {
        await ThrowAsync(1);

        async Task ThrowAsync<T>(T value)
        {
            await Task.Yield();
            throw new InvalidOperationException(text + value);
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

    public static void IteratorLocalFunction(string text)
    {
        Throw(1).ForEach(static _ => { });

        IEnumerable<int> Throw(int number)
        {
            yield return number > 0 ? throw new InvalidOperationException(text) : number;
        }
    }

    public static async Task AsyncIteratorLocalFunction(string text)
    {
        await foreach (var _ in ThrowAsync(1))
        {
            await Task.Yield();
        }

        async IAsyncEnumerable<int> ThrowAsync(int number)
        {
            await Task.Yield();
            yield return number > 0 ? throw new InvalidOperationException(text) : number;
        }
    }
}

file static class FileLocalSubject
{
    public static void Throw() => throw new InvalidOperationException();
}
