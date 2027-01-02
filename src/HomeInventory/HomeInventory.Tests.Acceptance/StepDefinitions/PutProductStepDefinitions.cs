using System.Globalization;
using HomeInventory.Contracts;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Tests.Acceptance.Drivers;
using HomeInventory.Tests.Acceptance.Support;
using HomeInventory.Tests.Framework;

namespace HomeInventory.Tests.Acceptance.StepDefinitions;

[Binding]
internal sealed class PutProductStepDefinitions(ScenarioContext context, IHomeInventoryApiDriver apiDriver, ICancellation cancellation)
{
    private static class Keys
    {
        public const string Login = nameof(Login);
    }

    private readonly ScenarioContext _context = context;
    private readonly IHomeInventoryApiDriver _apiDriver = apiDriver;
    private readonly ICancellation _cancellation = cancellation;
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;

    private string Token => _context.Get<LoginResponse>(Keys.Login).Token;

    [Given($"Area {Patterns.QuotedName} is empty")]
    public async Task GivenAreaIsEmpty(string area) => await _apiDriver.AddAreasAsync([area], _cancellation.Token);

    [Given($"User puts {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName} into {Patterns.QuotedName}")]
    [When($"User puts {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName} into {Patterns.QuotedName}")]
    public async Task WhenUserPutsProductIntoArea(string amount, string unit, string product, string area) =>
        await _apiDriver.Area.PutProductAsync(Token, await GetAreaIdAsync(area), new(product, amount.ParseDecimal(_culture.NumberFormat), _culture.TextInfo.ToTitleCase(unit)), _cancellation.Token);

    [Then($"{Patterns.QuotedName} should contain {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName}")]
    public async Task ThenAreaShouldContainProduct(string area, string amount, string unit, string product)
    {
        var products = await _apiDriver.Area.GetProductsAsync(Token, await GetAreaIdAsync(area), _cancellation.Token);
        products.Should().Equal(new AreaProductResponse(product, amount.ParseDecimal(_culture.NumberFormat), _culture.TextInfo.ToTitleCase(unit)));
    }

    private async Task<string> GetAreaIdAsync(string name)
    {
        var areas = await _apiDriver.Area.GetAllAsync(Token, _cancellation.Token);
        return areas.Single(a => a.Name == name).Id;
    }
}
