namespace HomeInventory.Scripts.Reports;

public static class Rounding
{
    extension(double value)
    {
        /// <summary>Converts a rate to percent with one decimal place, by default rounded down.</summary>
        public double ToPercent(MidpointRounding mode = MidpointRounding.ToNegativeInfinity) => (value * 1000).RoundTo(1, mode) / 10;

        public double RoundTo(int target, MidpointRounding mode = MidpointRounding.AwayFromZero) => Math.Round(value * target, mode) / target;
    }
}
