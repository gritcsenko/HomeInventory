namespace HomeInventory.Scripts.Reports;

public sealed record Account(string Login, string Type)
{
    public const string Bot = "Bot";

    public bool IsBot => Type == Bot;
}
