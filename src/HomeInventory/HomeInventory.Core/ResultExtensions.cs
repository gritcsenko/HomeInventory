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
    }
}
