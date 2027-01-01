using System.Runtime.CompilerServices;

namespace HomeInventory.Tests.Framework;

public static class ObjectNullExtensions
{
    public static T ThrowIfNull<T>(this T? value, [CallerArgumentExpression(nameof(value))] string? name = null)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(value, name);
        return value;
    }
}
