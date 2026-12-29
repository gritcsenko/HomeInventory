namespace HomeInventory.Scripts.Reports;

public static class DurationExtensions
{
    extension(TimeSpan duration)
    {
        /// <summary>Shows minutes and seconds, for example 61m 5s.</summary>
        public string FormatSeconds()
        {
            var rounded = duration.RoundTo(TimeSpan.FromSeconds(1));
            return $"{(int)rounded.TotalMinutes}m {rounded.Seconds}s";
        }

        /// <summary>Shows the two largest units down to minutes, for example 16m, 1h 5m or 2d 3h.</summary>
        public string FormatMinutes()
        {
            var rounded = duration.RoundTo(TimeSpan.FromMinutes(1));
            return rounded switch
            {
                { TotalHours: < 1 } => $"{rounded.Minutes}m",
                { TotalDays: < 1 } => $"{rounded.Hours}h {rounded.Minutes}m",
                _ => $"{rounded.Days}d {rounded.Hours}h",
            };
        }

        private TimeSpan RoundTo(TimeSpan unit) => unit * Math.Round(duration / unit, MidpointRounding.AwayFromZero);
    }
}
