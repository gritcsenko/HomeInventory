using HomeInventory.Web.Framework;

namespace HomeInventory.Web.Configuration;

internal sealed class HealthChecksUIOptions : IOptions
{
    public static SectionPath Section { get; } = "HealthChecksUI";

    public int EvaluationTimeInSeconds { get; init; } = 10;

    public TimeSpan EvaluationInterval => TimeSpan.FromSeconds(EvaluationTimeInSeconds);
}
