using HomeInventory.Contracts;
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
        public const string Login = nameof(Login);
    }

    private readonly ScenarioContext _context = context;
    private readonly IHomeInventoryApiDriver _apiDriver = apiDriver;
    private readonly ICancellation _cancellation = cancellation;

    [Given("Registered users")]
    public async Task GivenRegisteredUsers(DataTable table)
    {
        var requests = table.Rows.Select(CreateRegisterRequest).ToArray();
        foreach (var request in requests)
        {
            await _apiDriver.UserManagement.RegisterAsync(request, _cancellation.Token);
        }

        _context.SetAll(requests, Keys.RegisteredUsers);
    }

    [Given($"User {Patterns.QuotedName} is logged in")]
    public async Task GivenUserIsLoggedIn(string email) => await LogInAsync(email);

    [When($"User {Patterns.QuotedName} logs in")]
    public async Task WhenUserLogsIn(string email) => await LogInAsync(email);

    [Then("User should get an access token")]
    public void ThenUserShouldGetAnAccessToken()
    {
        var response = _context.Get<LoginResponse>(Keys.Login);
        response.Token.Should().NotBeEmpty();
    }

    private async Task LogInAsync(string email)
    {
        var user = _context.GetAll<RegisterRequest>(Keys.RegisteredUsers).Single(u => u.Email == email);
        var response = await _apiDriver.Authentication.LoginAsync(new(user.Email, user.Password), _cancellation.Token);
        _context.Set(response, Keys.Login);
    }

    private static RegisterRequest CreateRegisterRequest(DataTableRow row) => new(row["Email"], row["Password"]);
}
