namespace HomeInventory.Tests;

public static class DateTimeOffsetExtensions
{
    extension(DateTimeOffset source)
    {
        public DateTimeOffset DropSubSeconds() =>
            new(source.Year, source.Month, source.Day, source.Hour, source.Minute, source.Second, source.Offset);
    }
}
