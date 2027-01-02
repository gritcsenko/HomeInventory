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
        var requests = table.Rows.Select(CreateRegisterRequest).ToArray();
        foreach (var request in requests)
        {
            await _apiDriver.UserManagement.RegisterAsync(request, _cancellation.Token);
        }

        _context.SetAll(requests, Keys.RegisteredUsers);
    }

    [Given($"User {Patterns.QuotedName} logged in as {Patterns.QuotedName}")]
    public async Task GivenUserLoggedIn(string email, string alias) => await LogInAsync(email, alias);

    [When($"User {Patterns.QuotedName} logs in as {Patterns.QuotedName}")]
    public async Task WhenUserLogsIn(string email, string alias) => await LogInAsync(email, alias);

    [Then($"User {Patterns.QuotedName} should get an access token")]
    public void ThenUserShouldGetAnAccessToken(string alias) => _context.GetToken(alias).Should().NotBeEmpty();

    private async Task LogInAsync(string email, string alias)
    {
        var user = _context.GetAll<RegisterRequest>(Keys.RegisteredUsers).Single(u => u.Email == email);
        var response = await _apiDriver.Authentication.LoginAsync(new(user.Email, user.Password), _cancellation.Token);
        _context.SetLogin(alias, response);
    }

    private static RegisterRequest CreateRegisterRequest(DataTableRow row) => new(row["Email"], row["Password"]);
}
