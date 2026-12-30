namespace HomeInventory.Scripts.Reports;

/// <summary>The same value for people and for bots.</summary>
public sealed record PeopleAndBots<T>(T People, T Bots);
