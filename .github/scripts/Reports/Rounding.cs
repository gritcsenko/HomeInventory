namespace HomeInventory.Scripts.Reports;

public static class Rounding
{
    extension(double value)
    {
        /// <summary>Converts a rate to percent with one decimal place, rounded down.</summary>
        public double ToPercent() => Math.Floor(value * 1000) / 10;

        public double RoundToTenth() => Math.Round(value * 10, MidpointRounding.AwayFromZero) / 10;

        public double RoundToHundredth() => Math.Round(value * 100, MidpointRounding.AwayFromZero) / 100;
    }
}
