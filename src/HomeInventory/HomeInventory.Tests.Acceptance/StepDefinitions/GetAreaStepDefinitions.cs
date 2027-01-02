using System.Globalization;
using HomeInventory.Contracts;
using HomeInventory.Contracts.StorageManagement;
using HomeInventory.Tests.Acceptance.Drivers;
using HomeInventory.Tests.Acceptance.Support;
using HomeInventory.Tests.Framework;

namespace HomeInventory.Tests.Acceptance.StepDefinitions;

[Binding]
internal sealed class GetAreaStepDefinitions(ScenarioContext context, IHomeInventoryApiDriver apiDriver, ICancellation cancellation)
{
    private static class Keys
    {
        public const string Products = nameof(Products);
        public const string Areas = nameof(Areas);
        public const string Login = nameof(Login);
    }

    private readonly ScenarioContext _context = context;
    private readonly IHomeInventoryApiDriver _apiDriver = apiDriver;
    private readonly ICancellation _cancellation = cancellation;
    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;

    [Given(@"Following environment")]
    public void GivenFollowingEnvironment(DataTable table) => _context.SetAll(table.Rows.Select(CreateAvailableProduct), Keys.Products);

    [Given(@"Following areas")]
    public async Task GivenFollowingAreas(DataTable table) => await _apiDriver.AddAreasAsync(GetNames(table), _cancellation.Token);

    [When(@"User gets all available areas")]
    public async Task WhenUserGetsAllAvailableAreas()
    {
        var login = _context.Get<LoginResponse>(Keys.Login);
        var areas = await _apiDriver.Area.GetAllAsync(login.Token, _cancellation.Token);
        _context.SetAll(areas, Keys.Areas);
    }

    [Then(@"List of areas should contain")]
    public void ThenListOfAreasShouldContain(DataTable table) =>
        _context.GetAll<AreaResponse>(Keys.Areas)
            .Select(static a => a.Name)
            .Should().BeEquivalentTo(GetNames(table));

    private AvailableProductData CreateAvailableProduct(DataTableRow row) =>
        new(
            storeName: row["Store"],
            productName: row["Product"],
            price: row["Price"].ParseDecimal(_culture.NumberFormat),
            date: row["Expiration"].ParseDate(formatProvider: _culture.DateTimeFormat),
            volume: row["UnitVolume"].ParseDecimal(_culture.NumberFormat));

    private static IEnumerable<string> GetNames(DataTable table) => table.Rows.Select(static row => row["Area"]);
}
