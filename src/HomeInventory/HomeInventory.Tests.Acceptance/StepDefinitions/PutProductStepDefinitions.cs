using System.Globalization;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Domain.ValueObjects;
using HomeInventory.Tests.Acceptance.Drivers;
using HomeInventory.Tests.Acceptance.Support;
using HomeInventory.Tests.Framework;

namespace HomeInventory.Tests.Acceptance.StepDefinitions;

[Binding]
internal sealed class PutProductStepDefinitions(ScenarioContext context, IHomeInventoryApiDriver apiDriver, ICancellation cancellation)
{
    private static class Keys
    {
        public const string Products = nameof(Products);
    }

    private readonly ScenarioContext _context = context;
    private readonly IHomeInventoryApiDriver _apiDriver = apiDriver;
    private readonly ICancellation _cancellation = cancellation;
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;

    [Given($"Area {Patterns.QuotedName} is empty")]
    public async Task GivenAreaIsEmpty(string area) => await _apiDriver.AddAreasAsync([area], _cancellation.Token);

    [Given($"User {Patterns.QuotedName} has put {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName} into {Patterns.QuotedName}")]
    public async Task GivenUserHasPutProductIntoArea(string alias, string amount, string unit, string product, string area) =>
        await PutProductAsync(alias, area, product, amount, unit);

    [When($"User {Patterns.QuotedName} puts {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName} into {Patterns.QuotedName}")]
    public async Task WhenUserPutsProductIntoArea(string alias, string amount, string unit, string product, string area) =>
        await PutProductAsync(alias, area, product, amount, unit);

    [When($"User {Patterns.QuotedName} looks into {Patterns.QuotedName}")]
    public async Task WhenUserLooksIntoArea(string alias, string area)
    {
        var token = _context.GetToken(alias);
        var products = await _apiDriver.Area.GetProductsAsync(token, await GetAreaIdAsync(token, area), _cancellation.Token);
        _context.SetAll(products, GetProductsKey(alias));
    }

    [Then($"{Patterns.QuotedName} should contain {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName}")]
    public async Task ThenAreaShouldContainProduct(string area, string amount, string unit, string product)
    {
        var products = await _apiDriver.GetProductsAsync(area, _cancellation.Token);
        products.Should().Equal(new ProductAmount(new(product), new(ParseAmount(amount), AmountUnit.Parse(ParseUnit(unit)))));
    }

    [Then($"User {Patterns.QuotedName} should see {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName}")]
    public void ThenUserShouldSeeProduct(string alias, string amount, string unit, string product) =>
        _context.GetAll<AreaProductResponse>(GetProductsKey(alias)).Should().Equal(new AreaProductResponse(product, ParseAmount(amount), ParseUnit(unit)));

    private async Task PutProductAsync(string alias, string area, string product, string amount, string unit)
    {
        var token = _context.GetToken(alias);
        await _apiDriver.Area.PutProductAsync(token, await GetAreaIdAsync(token, area), new(product, ParseAmount(amount), ParseUnit(unit)), _cancellation.Token);
    }

    private async Task<string> GetAreaIdAsync(string token, string name)
    {
        var areas = await _apiDriver.Area.GetAllAsync(token, _cancellation.Token);
        return areas.Single(a => a.Name == name).Id;
    }

    private decimal ParseAmount(string amount) => amount.ParseDecimal(_culture.NumberFormat);

    private string ParseUnit(string unit) => _culture.TextInfo.ToTitleCase(unit);

    private static string GetProductsKey(string alias) => $"{Keys.Products} {alias}";
}
