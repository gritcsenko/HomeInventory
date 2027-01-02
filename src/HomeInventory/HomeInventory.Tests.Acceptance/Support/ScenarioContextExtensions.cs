using HomeInventory.Contracts;
using HomeInventory.Contracts.UserManagement;

namespace HomeInventory.Tests.Acceptance.Support;

internal static class ScenarioContextExtensions
{
    private static class Keys
    {
        public const string RegisteredUsers = nameof(RegisteredUsers);
    }

    extension(ScenarioContext context)
    {
        public async ValueTask SetAllAsync<T>(IAsyncEnumerable<T> source, string key) =>
            context.Set(await source.ToArrayAsync(), key);

        public void SetAll<T>(IEnumerable<T> source, string key) =>
            context.Set(source.ToArray(), key);

        public IEnumerable<T> GetAll<T>(string key) =>
            context.Get<T[]>(key);

        public void SetRegisteredUsers(IEnumerable<RegisterRequest> users) =>
            context.SetAll(users, Keys.RegisteredUsers);

        public LoginRequest GetLoginRequest(string email)
        {
            var user = context.GetAll<RegisterRequest>(Keys.RegisteredUsers).Single(u => u.Email == email);
            return new(user.Email, user.Password);
        }
    }
}
