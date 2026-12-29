namespace HomeInventory.Scripts.Reports;

public sealed record Account(string Login, string Type)
{
    public bool IsBot => Type == "Bot";
}
