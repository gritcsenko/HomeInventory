namespace HomeInventory.Core;

public static class Functional
{
    public static T Identity<T>(T input)
        => input;

    public static void None<T>(T _)
    {
        // intentionally empty
    }

    public static Func<T, bool> ToFunc<T>(Action<T> action, bool returnValue) =>
        o =>
        {
            action(o);
            return returnValue;
        };
}
