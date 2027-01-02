using HomeInventory.Contracts.UserManagement;
using HomeInventory.Tests.Acceptance.Drivers;
using HomeInventory.Tests.Acceptance.Support;
using HomeInventory.Tests.Framework;

namespace HomeInventory.Tests.Acceptance.StepDefinitions;

[Binding]
internal sealed class UserLoginStepDefinitions(ScenarioContext context, IHomeInventoryApiDriver apiDriver, ICancellation cancellation)
{
    private static class Keys
    {
        public const string RegisteredUsers = nameof(RegisteredUsers);
    }

    private readonly ScenarioContext _context = context;
    private readonly IHomeInventoryApiDriver _apiDriver = apiDriver;
    private readonly ICancellation _cancellation = cancellation;

    [Given("Registered users")]
    public async Task GivenRegisteredUsers(DataTable table)
    {
        var requests = table.Rows.ToDictionary(static row => row["Name"], CreateRegisterRequest);
        foreach (var request in requests.Values)
        {
            await _apiDriver.UserManagement.RegisterAsync(request, _cancellation.Token);
        }

        _context.Set(requests, Keys.RegisteredUsers);
    }

    [Given($"User {Patterns.QuotedName} is logged in")]
    public async Task GivenUserIsLoggedIn(string user) => await LogInAsync(user);

    [When($"User {Patterns.QuotedName} logs in")]
    public async Task WhenUserLogsIn(string user) => await LogInAsync(user);

    [Then($"User {Patterns.QuotedName} should get an access token")]
    public void ThenUserShouldGetAnAccessToken(string user) => _context.GetToken(user).Should().NotBeEmpty();

    private async Task LogInAsync(string user)
    {
        var registered = _context.Get<Dictionary<string, RegisterRequest>>(Keys.RegisteredUsers)[user];
        var response = await _apiDriver.Authentication.LoginAsync(new(registered.Email, registered.Password), _cancellation.Token);
        _context.SetLogin(user, response);
    }

    private static RegisterRequest CreateRegisterRequest(DataTableRow row) => new(row["Email"], row["Password"]);
}
