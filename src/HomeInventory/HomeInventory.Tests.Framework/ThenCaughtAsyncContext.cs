namespace HomeInventory.Tests.Framework;

public class ThenCaughtAsyncContext(VariablesContainer variables, IVariable<Func<Task>> actionVariable) : BaseContext(variables)
{
    private readonly IVariable<Func<Task>> _actionVariable = actionVariable;

    public async Task ExceptionAsync<TException>(Action<ExceptionAssertions<TException>> assert)
        where TException : Exception =>
        assert(await GetExceptionAsync<TException>());

    private async Task<ExceptionAssertions<TException>> GetExceptionAsync<TException>()
        where TException : Exception
    {
        var action = GetValue(_actionVariable);
        return await action.Should().ThrowExactlyAsync<TException>();
    }
}
