using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;

namespace HomeInventory.Core;

public readonly union Result<T>(T, Error) : IEquatable<Result<T>>
{
    public bool IsSuccess => this.Value is T;

    public bool IsFail => this.Value is Error;

    public static bool operator ==(Result<T> a, Result<T> b) =>
        a.Equals(b);

    public static bool operator !=(Result<T> a, Result<T> b) =>
        !a.Equals(b);

    [SuppressMessage("Usage", "CA2225:Operator overloads have named alternates", Justification = "IsSuccess/IsFail are present")]
    public static bool operator true(Result<T> result) => result.IsSuccess;

    public static bool operator false(Result<T> result) => result.IsFail;

    [SuppressMessage("Usage", "CA2225:Operator overloads have named alternates", Justification = "Needed for &&")]
    public static Result<T> operator &(Result<T> a, Result<T> b) => a.IsSuccess(out _, out _) ? b : a;

    [Pure]
    public Result<TResult> Select<TResult>(Func<T, TResult> selector) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => selector(success),
            false => error,
        };

    [Pure]
    public Result<TResult> SelectMany<TResult>(Func<T, Result<TResult>> selector) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => selector(success),
            false => error,
        };

    [Pure]
    public TResult Match<TResult>(Func<T, TResult> onSuccess, Func<Error, TResult> onError) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => onSuccess(success),
            false => onError(error),
        };

    [Pure]
    public async Task<Result<TResult>> SelectAsync<TResult>(Func<T, Task<TResult>> selector) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => await selector(success),
            false => error,
        };

    [Pure]
    public async Task<Result<TResult>> SelectManyAsync<TResult>(Func<T, Task<Result<TResult>>> selector) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => await selector(success),
            false => error,
        };

    [Pure]
    public async Task<TResult> MatchAsync<TResult>(Func<T, Task<TResult>> onSuccess, Func<Error, TResult> onError) =>
        this.IsSuccess(out var success, out var error) switch
        {
            true => await onSuccess(success),
            false => onError(error),
        };

    public Error ThrowIfSuccess(Func<T, Exception> onSuccess)
    {
        if (this.IsSuccess(out var success, out var error))
        {
            onSuccess(success).Rethrow();
        }

        return error;
    }

    public T ThrowIfFailed() => ThrowIfFailed(static error => error.ToException());

    public T ThrowIfFailed(Func<Error, Exception> onError) =>
        this.IsSuccess(out var success, out var error)
            ? success
            : onError(error).Rethrow<T>();


    public Result<T> IfSuccess(Action<T> onSuccess)
    {
        if (this.IsSuccess(out var success, out _))
        {
            onSuccess(success);
        }

        return this;
    }

    public async Task<Result<T>> IfSuccessAsync(Func<T, Task> onSuccess)
    {
        if (this.IsSuccess(out var success, out _))
        {
            await onSuccess(success);
        }

        return this;
    }

    public bool Equals(Result<T> other) => Equals(Value, other.Value);

    public override bool Equals(object? obj) => obj is Result<T> other && Equals(other);

    public override int GetHashCode() => Value != null ? Value.GetHashCode() : 0;

    public Optional<T> SuccessOrNone() =>
        this.IsSuccess(out var success, out _)
            ? success
            : None.Default;

    public Optional<Error> FailureOrNone() =>
        this.IsSuccess(out _, out var error)
            ? None.Default
            : error;
}
