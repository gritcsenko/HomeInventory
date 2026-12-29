using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;

namespace HomeInventory.Core;

public static class ResultExtensions
{
    extension<T, TError>(Result<T, TError> result)
        where TError : Error
    {
        [Pure]
        public bool IsSuccess([NotNullWhen(true)] out T? success, [NotNullWhen(false)] out TError? error)
        {
            switch (result)
            {
                case T value:
                    success = value;
                    error = null;
                    return true;
                case TError err:
                    success = default;
                    error = err;
                    return false;
            }

            throw new InvalidOperationException("Result contains neither a value nor a error");
        }

        [Pure]
        public async Task<Result<TResult, TError>> SelectAsync<TResult>(Func<T, Task<TResult>> selector) =>
            result.IsSuccess(out var success, out var error) switch
            {
                true => await selector(success),
                false => error,
            };

        [Pure]
        public async Task<TResult> MatchAsync<TResult>(Func<T, Task<TResult>> onSuccess, Func<TError, TResult> onError) =>
            result.IsSuccess(out var success, out var error) switch
            {
                true => await onSuccess(success),
                false => onError(error),
            };
    }
}
