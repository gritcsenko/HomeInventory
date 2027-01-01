using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using System.Text.Json.Serialization;

namespace HomeInventory.Core;

[JsonUnion]
[SuppressMessage("Naming", "CA1710:Identifiers should have correct suffix", Justification = "By design")]
public readonly union Optional<T>(T, None) : IEquatable<Optional<T>>, IReadOnlyCollection<T>
{
    public bool IsNone =>
        Value is not T or None;

    public bool IsSome =>
        Value is T and not None;

    public int Count => IsSome ? 1 : 0;

    public static bool operator ==(Optional<T> a, Optional<T> b) =>
        a.Equals(b);

    public static bool operator !=(Optional<T> a, Optional<T> b) =>
        !a.Equals(b);

    [SuppressMessage("Usage", "CA2225:Operator overloads have named alternates", Justification = "IsNone/IsSome are present")]
    public static bool operator true(Optional<T> optional) => optional.IsSome;

    public static bool operator false(Optional<T> optional) => optional.IsNone;

    [SuppressMessage("Usage", "CA2225:Operator overloads have named alternates", Justification = "Needed for &&")]
    public static Optional<T> operator &(Optional<T> a, Optional<T> b) => a.IsSome ? b : a;

    public IEnumerator<T> GetEnumerator() => AsEnumerable().GetEnumerator();

    [Pure]
    public override int GetHashCode() =>
        (Value is T value and not None ? value.GetHashCode() : 0);

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    [Pure]
    public override bool Equals(object? obj) =>
        obj is Optional<T> option && Equals(option);

    [Pure]
    public bool Equals(Optional<T> other) =>
        this.IsSome(out var some) ? some.Equals(other.Value) : other.IsNone;

    [Pure]
    public Optional<T> Do(Action<T> action)
    {
        if (this.IsSome(out var some))
        {
            action(some);
        }

        return this;
    }

    [Pure]
    public Optional<TResult> Select<TResult>(Func<T, TResult> selector)
    {
        if (this.IsSome(out var some))
        {
            return selector(some);
        }

        return None.Default;
    }

    public Optional<TResult> SelectMany<TOther, TResult>(Func<T, Optional<TOther>> selector, Func<T, TOther, TResult> resultSelector)
    {
        if (this.IsSome(out var some))
        {
            return selector(some).Select(o => resultSelector(some, o));
        }

        return None.Default;
    }

    public Optional<TResult> SelectMany<TResult>(Func<T, Optional<TResult>> selector)
    {
        if (this.IsSome(out var some))
        {
            return selector(some);
        }

        return None.Default;
    }

    [Pure]
    public T IfNone(Func<T> onNone) =>
        this.IsNone(out var some) ? onNone() : some;

    [Pure]
    public T IfNone(T onNone) =>
        this.IsNone(out var some) ? onNone : some;

    public bool IfNone(Action onNone)
    {
        if (IsNone)
        {
            onNone();
            return true;
        }

        return false;
    }

    public bool IfSome(Action<T> onSome)
    {
        if (this.IsSome(out var some))
        {
            onSome(some);
            return true;
        }

        return false;
    }

    [Pure]
    public IEnumerable<T> AsEnumerable()
    {
        if (this.IsSome(out var some))
        {
            yield return some;
        }
    }

    [Pure]
    public TResult Match<TResult>(Func<T, TResult> onSome, Func<TResult> onNone) =>
        this.IsSome(out var some) ? onSome(some) : onNone();

    [Pure]
    public TResult Match<TResult>(Func<T, TResult> onSome, TResult onNone) =>
        this.IsSome(out var some) ? onSome(some) : onNone;

    public void Match(Action<T> onSome, Action onNone)
    {
        if (this.IsSome(out var some))
        {
            onSome(some);
        }
        else
        {
            onNone();
        }
    }

    [Pure]
    public Optional<T> Coalesce(Func<Optional<T>> secondFunc) =>
        this.IsSome(out var some) switch
        {
            true => some,
            false => secondFunc(),
        };

    [Pure]
    public T Or(Func<T> onNone) =>
        this.IsSome(out var some) switch
        {
            true => some,
            false => onNone(),
        };

    [Pure]
    public T Or(T alternative) =>
        this.IsSome(out var some) switch
        {
            true => some,
            false => alternative,
        };

    public T? OrDefault() =>
        this.IsSome(out var some) switch
        {
            true => some,
            false => default,
        };

    [Pure]
    public Optional<T> Where(Func<T, bool> predicate) =>
        this.IsSome(out var some) && predicate(some) ? some : None.Default;

    public T ThrowIfNone(Func<Exception> exceptionFactory) =>
        IfNone(() => exceptionFactory().Rethrow<T>());
}
