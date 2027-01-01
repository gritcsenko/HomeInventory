namespace HomeInventory.Core;

public static class BooleanExtensions
{
    extension(bool value)
    {
        public bool Else(Action action)
        {
            if (!value)
            {
                action();
            }

            return value;
        }
    }
}
