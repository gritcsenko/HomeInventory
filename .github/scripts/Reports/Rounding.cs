namespace HomeInventory.Scripts.Reports;

public static class Rounding
{
    extension(double value)
    {
        /// <summary>Converts a rate to percent with one decimal place, rounded down.</summary>
        public double ToPercent() => (value * 1000).RoundTo(1, MidpointRounding.ToNegativeInfinity) / 10;

        public double RoundTo(int target, MidpointRounding mode = MidpointRounding.AwayFromZero) => Math.Round(value * target, mode) / target;
    }
}
