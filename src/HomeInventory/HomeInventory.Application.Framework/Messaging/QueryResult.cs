namespace HomeInventory.Application.Framework.Messaging;

public static class QueryResult
{
    public static IQueryResult<TResponse> From<TResponse>(TResponse response)
        where TResponse : notnull
        => new QueryResult<TResponse>(response);

    public static IQueryResult<TResponse> From<TResponse>(Result<TResponse, Error> result)
        where TResponse : notnull
        => new QueryResult<TResponse>(result);
}

public sealed class QueryResult<TResponse>(Result<TResponse, Error> result) : IQueryResult<TResponse>
    where TResponse : notnull
{
    private readonly Result<TResponse, Error> _result = result;

    public TResponse Success => _result.ThrowIfFailed(_ => throw new InvalidOperationException("Must be successful"));

    public bool IsFail => _result.IsFail;

    public bool IsSuccess => _result.IsSuccess;

    public Error Fail => _result.ThrowIfSuccess(_ => throw new InvalidOperationException("Must be failed"));

    object IQueryResult.Success => Success;

    public bool Equals(TResponse other) => _result.Equals(other);

    public void IfSuccess(Action<TResponse> onSuccess) => _result.IfSuccess(onSuccess);

    public TResult Match<TResult>(Func<TResponse, TResult> onSuccess, Func<Error, TResult> onFail) => _result.Match(onSuccess, onFail);
}
