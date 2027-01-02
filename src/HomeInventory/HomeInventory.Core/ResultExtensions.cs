using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;

namespace HomeInventory.Core;

public static class ResultExtensions
{
    extension<T>(Result<T> result)
    {
        [Pure]
        public bool IsSuccess([NotNullWhen(true)] out T? success, [NotNullWhen(false)] out Error? error)
        {
            switch (result)
            {
                case T value:
                    success = value;
                    error = null;
                    return true;
                case Error err:
                    success = default;
                    error = err;
                    return false;
            }

            throw new InvalidOperationException("Result contains neither a value nor a error");
        }
    }

    extension<T>(Task<Result<T>> resultTask)
    {
        public async Task<Result<TResult>> SelectAsync<TResult>(Func<T, Task<TResult>> asyncSelector)
        {
            var result = await resultTask;
            return await result.SelectAsync(asyncSelector);
        }

        public async Task<Result<TResult>> SelectManyAsync<TResult>(Func<T, Result<TResult>> selector)
        {
            var result = await resultTask;
            return result.SelectMany(selector);
        }
    }

    extension(Result<None> result)
    {
        [Pure]
        public bool IsSuccess([NotNullWhen(false)] out Error? error) => result.IsSuccess(out _, out error);

        [Pure]
        public bool IsFailure([NotNullWhen(true)] out Error? error) => !result.IsSuccess(out error);
    }
}
