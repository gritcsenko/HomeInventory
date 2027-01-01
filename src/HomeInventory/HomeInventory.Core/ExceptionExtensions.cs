using System.Diagnostics.CodeAnalysis;
using System.Runtime.ExceptionServices;

namespace HomeInventory.Core;

public static class ExceptionExtensions
{
    extension(Exception e)
    {
        /// <summary>Throw the error as an exception</summary>
        [DoesNotReturn]
        public void Rethrow() =>
            ExceptionDispatchInfo.Capture(e).Throw();

        /// <summary>Throw the error as an exception</summary>
        [DoesNotReturn]
        public T Rethrow<T>()
        {
            e.Rethrow();
            return default;
        }
    }
}
