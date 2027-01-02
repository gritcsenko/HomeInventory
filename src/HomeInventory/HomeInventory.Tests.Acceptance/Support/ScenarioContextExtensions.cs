using HomeInventory.Contracts;

namespace HomeInventory.Tests.Acceptance.Support;

internal static class ScenarioContextExtensions
{
    extension(ScenarioContext context)
    {
        public async ValueTask SetAllAsync<T>(IAsyncEnumerable<T> source, string key) =>
            context.Set(await source.ToArrayAsync(), key);

        public void SetAll<T>(IEnumerable<T> source, string key) =>
            context.Set(source.ToArray(), key);

        public IEnumerable<T> GetAll<T>(string key) =>
            context.Get<T[]>(key);

        public void SetLogin(string user, LoginResponse login) =>
            context.Set(login, GetLoginKey(user));

        public string GetToken(string user) =>
            context.Get<LoginResponse>(GetLoginKey(user)).Token;
    }

    private static string GetLoginKey(string user) => $"Login {user}";
}
