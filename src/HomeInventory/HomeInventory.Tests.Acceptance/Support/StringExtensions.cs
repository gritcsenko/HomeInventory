namespace HomeInventory.Tests.Acceptance.Support;

internal static class StringExtensions
{
    extension(string text)
    {
        public DateOnly ParseDate(string format = "MM/dd/yyyy", IFormatProvider? formatProvider = null) => DateOnly.ParseExact(text, format, formatProvider);

        public decimal ParseDecimal(IFormatProvider? formatProvider = null) => decimal.Parse(text, formatProvider);
    }
}
