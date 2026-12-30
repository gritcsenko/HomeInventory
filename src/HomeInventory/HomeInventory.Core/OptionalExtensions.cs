using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;

namespace HomeInventory.Core;

public static class OptionalExtensions
{
    extension<T>(Optional<T> optional)
    {
        [Pure]
        public bool IsSome([NotNullWhen(true)] out T? value)
        {
            if (optional.Value is T t)
            {
                value = t;
                return true;
            }

            value = default;
            return false;
        }

        [Pure]
        public bool IsNone([NotNullWhen(false)] out T? value)
        {
            if (optional.Value is T t)
            {
                value = t;
                return false;
            }

            value = default;
            return true;
        }

        public async Task<Optional<T>> IfAsync(Func<T, CancellationToken, Task<bool>> asyncCondition, CancellationToken cancellationToken = default) =>
            optional.IsSome(out var some) && await asyncCondition(some, cancellationToken)
                ? some
                : None.Default;

        public Result<T> ErrorIfNone(Error error) =>
            optional.Select(x => (Result<T>)x).IfNone(error);
    }

    extension<T>(Task<Optional<T>> optionalTask)
    {
        public async Task<Optional<TResult>> SelectAsync<TResult>(Func<T, CancellationToken, Task<TResult>> asyncSelector, CancellationToken cancellationToken = default)
        {
            var optional = await optionalTask;
            if (optional.IsSome(out var some))
            {
                return await asyncSelector(some, cancellationToken);
            }

            return None.Default;
        }

        public async Task<Optional<TResult>> SelectAsync<TResult>(Func<T, Task<TResult>> asyncSelector)
        {
            var optional = await optionalTask;
            if (optional.IsSome(out var some))
            {
                return await asyncSelector(some);
            }

            return None.Default;
        }


        public async Task<Optional<TResult>> SelectAsync<TResult>(Func<T, TResult> selector)
        {
            var optional = await optionalTask;
            if (optional.IsSome(out var some))
            {
                return selector(some);
            }

            return None.Default;
        }
    }

    extension<T>(Optional<Optional<T>> optional)
    {
        public Optional<T> Flatten() =>
            optional.SelectMany(Functional.Identity);
    }

    extension<T>(T? value)
        where T : class
    {
        public Optional<T> NoneIfNull() =>
            value is not null ? value : None.Default;
    }

    extension<T>(Optional<Result<T>> option)
    {
        public Result<T> ErrorIfNone(Func<Error> errorFactory) =>
            option.IfNone(() => errorFactory());
    }

    extension<T>(T? nullable)
        where T : struct
    {
        public Optional<T> ToOptional() =>
            nullable is not null ? nullable.Value : None.Default;
    }

    extension<T>(IEnumerable<T> enumerable)
    {
        public Optional<T> ToOptional()
        {
            using (var enumerator = enumerable.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    return enumerator.Current;
                }
            }

            return None.Default;
        }
    }
}
