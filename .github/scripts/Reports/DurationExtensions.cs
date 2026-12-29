namespace HomeInventory.Scripts.Reports;

public static class DurationExtensions
{
    extension(TimeSpan duration)
    {
        /// <summary>Shows the two largest units, for example 1m 31s, 1h 5m or 2d 3h.</summary>
        public string Format()
        {
            var rounded = duration.RoundTo(duration.TotalHours < 1 ? TimeSpan.FromSeconds(1) : TimeSpan.FromMinutes(1));
            return rounded switch
            {
                { TotalHours: < 1 } => $"{rounded.Minutes}m {rounded.Seconds}s",
                { TotalDays: < 1 } => $"{rounded.Hours}h {rounded.Minutes}m",
                _ => $"{rounded.Days}d {rounded.Hours}h",
            };
        }

        private TimeSpan RoundTo(TimeSpan unit) => unit * Math.Round(duration / unit, MidpointRounding.AwayFromZero);
    }
}
