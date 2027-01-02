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

        public void SetLogin(string alias, LoginResponse login) =>
            context.Set(login, GetLoginKey(alias));

        public string GetToken(string alias) =>
            context.Get<LoginResponse>(GetLoginKey(alias)).Token;
    }

    private static string GetLoginKey(string alias) => $"Login {alias}";
}
