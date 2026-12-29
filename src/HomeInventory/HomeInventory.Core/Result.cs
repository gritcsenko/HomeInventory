using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;

namespace HomeInventory.Core;

public readonly union Result<T, TError>(T, TError) : IEquatable<Result<T, TError>>
    where TError : Error
{
    public bool IsSuccess => this.Value is T;

    public bool IsFail => this.Value is TError;

    public static bool operator ==(Result<T, TError> a, Result<T, TError> b) =>
        a.Equals(b);

    public static bool operator !=(Result<T, TError> a, Result<T, TError> b) =>
        !a.Equals(b);

    [SuppressMessage("Usage", "CA2225:Operator overloads have named alternates", Justification = "IsSuccess/IsFail are present")]
    public static bool operator true(Result<T, TError> result) => result.IsSuccess;

    public static bool operator false(Result<T, TError> result) => result.IsFail;

    [Pure]
    public Result<TResult, TError> Select<TResult>(Func<T, TResult> selector) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => selector(success),
            false => error,
        };

    [Pure]
    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<TError, TResult> onError) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => onSuccess(success),
            false => onError(error),
        };

    [Pure]
    public async Task<Result<TResult, TError>> SelectAsync<TResult>(Func<T, Task<TResult>> selector) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => await selector(success),
            false => error,
        };

    [Pure]
    public async Task<TResult> MatchAsync<TResult>(Func<T, Task<TResult>> onSuccess, Func<TError, TResult> onError) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => await onSuccess(success),
            false => onError(error),
        };

    public TError ThrowIfSuccess(Func<T, Exception> onSuccess)
    {
        if (this.IsSuccess(out var success, out var error))
        {
            onSuccess(success).Rethrow();
        }

        return error;
    }

    public T ThrowIfFailed(Func<TError, Exception> onError)
    {
        if (this.IsSuccess(out var success, out var error))
        {
            return success;
        }

        onError(error).Rethrow();
        throw new InvalidOperationException();
    }

    public Result<T, TError> IfSuccess(Action<T> onSuccess)
    {
        if (this.IsSuccess(out var success, out _))
        {
            onSuccess(success);
        }

        return this;
    }

    public async Task<Result<T, TError>> IfSuccessAsync(Func<T, Task> onSuccess)
    {
        if (this.IsSuccess(out var success, out _))
        {
            await onSuccess(success);
        }

        return this;
    }

    public bool Equals(Result<T, TError> other) => Equals(Value, other.Value);

    public override bool Equals(object? obj) => obj is Result<T, TError> other && Equals(other);

    public override int GetHashCode() => Value != null ? Value.GetHashCode() : 0;

    public Optional<T> SuccessOrNone() =>
        this.IsSuccess(out var success, out _)
            ? success
            : None.Default;

    public Optional<TError> FailureOrNone() =>
        this.IsSuccess(out _, out var error)
            ? None.Default
            : error;
}
