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
        public const string Products = nameof(Products);
    }

    private readonly ScenarioContext _context = context;
    private readonly IHomeInventoryApiDriver _apiDriver = apiDriver;
    private readonly ICancellation _cancellation = cancellation;
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;

    private string Token => _context.Get<LoginResponse>(Keys.Login).Token;

    [Given($"Area {Patterns.QuotedName} is empty")]
    public async Task GivenAreaIsEmpty(string area) => await _apiDriver.AddAreasAsync([area], _cancellation.Token);

    [Given($"User {Patterns.QuotedName} has put {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName} into {Patterns.QuotedName}")]
    public async Task GivenUserHasPutProductIntoArea(string email, string amount, string unit, string product, string area)
    {
        var login = await _apiDriver.Authentication.LoginAsync(_context.GetLoginRequest(email), _cancellation.Token);
        await PutProductAsync(login.Token, area, product, amount, unit);
    }

    [When($"User puts {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName} into {Patterns.QuotedName}")]
    public async Task WhenUserPutsProductIntoArea(string amount, string unit, string product, string area) =>
        await PutProductAsync(Token, area, product, amount, unit);

    [When($"User looks into {Patterns.QuotedName}")]
    public async Task WhenUserLooksIntoArea(string area) => _context.SetAll(await GetProductsAsync(area), Keys.Products);

    [Then($"{Patterns.QuotedName} should contain {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName}")]
    public async Task ThenAreaShouldContainProduct(string area, string amount, string unit, string product)
    {
        var products = await GetProductsAsync(area);
        products.Should().Equal(CreateProduct(product, amount, unit));
    }

    [Then($"User should see {Patterns.CountWithDecimals} {Patterns.Unit} of {Patterns.QuotedName}")]
    public void ThenUserShouldSeeProduct(string amount, string unit, string product) =>
        _context.GetAll<AreaProductResponse>(Keys.Products).Should().Equal(CreateProduct(product, amount, unit));

    private async Task PutProductAsync(string token, string area, string product, string amount, string unit) =>
        await _apiDriver.Area.PutProductAsync(token, await GetAreaIdAsync(token, area), new(product, ParseAmount(amount), ParseUnit(unit)), _cancellation.Token);

    private async Task<IEnumerable<AreaProductResponse>> GetProductsAsync(string area) =>
        await _apiDriver.Area.GetProductsAsync(Token, await GetAreaIdAsync(Token, area), _cancellation.Token);

    private async Task<string> GetAreaIdAsync(string token, string name)
    {
        var areas = await _apiDriver.Area.GetAllAsync(token, _cancellation.Token);
        return areas.Single(a => a.Name == name).Id;
    }

    private AreaProductResponse CreateProduct(string product, string amount, string unit) =>
        new(product, ParseAmount(amount), ParseUnit(unit));

    private decimal ParseAmount(string amount) => amount.ParseDecimal(_culture.NumberFormat);

    private string ParseUnit(string unit) => _culture.TextInfo.ToTitleCase(unit);
}
