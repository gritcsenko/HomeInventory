using FluentValidation.Results;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using HomeInventory.Application.Framework.Messaging;

namespace HomeInventory.Web.Framework.Infrastructure;

public static class ProblemDetailsFactoryExtensions
{
    extension(IProblemDetailsFactory factory)
    {
        public ProblemDetails Convert(IEnumerable<ValidationResult> results, string traceIdentifier) =>
            factory.ConvertToProblem([.. results.SelectMany(static r => r.Errors.Select(static x => x.ToError()))], traceIdentifier);

        public Results<Ok<TResponse>, ProblemHttpResult> MatchToOk<T, TResponse>(IQueryResult<T> errorOrResult, Func<T, TResponse> onValue, string traceIdentifier)
            where T : notnull =>
            errorOrResult.Match<Results<Ok<TResponse>, ProblemHttpResult>>(
                value => TypedResults.Ok(onValue(value)),
                error =>
                {
                    var problem = factory.ConvertToProblem([error], traceIdentifier);
                    return TypedResults.Problem(problem);
                });
    }

    extension(ValidationFailure failure)
    {
        private ValidationError ToError() =>
            new(failure.ErrorMessage, failure.AttemptedValue);
    }
}
