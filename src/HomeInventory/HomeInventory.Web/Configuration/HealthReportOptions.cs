using HomeInventory.Web.Framework;

namespace HomeInventory.Web.Configuration;

internal sealed class HealthReportOptions : IOptions
{
    public static SectionPath Section { get; } = nameof(HealthReportOptions);

    public TimeSpan Interval { get; init; } = TimeSpan.FromSeconds(10);
}
