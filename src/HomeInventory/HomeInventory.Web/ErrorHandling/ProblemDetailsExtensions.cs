using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HomeInventory.Web.ErrorHandling;

internal static class ProblemDetailsExtensions
{
    public static ValidationProblemDetails ApplyErrors(this ValidationProblemDetails problemDetails, ModelStateDictionary modelStateDictionary)
    {
        problemDetails.Errors = modelStateDictionary.ToErrorDictionary();
        return problemDetails;
    }

    extension<TProblem>(TProblem problemDetails)
        where TProblem : ProblemDetails
    {
        public TProblem ApplyProblemDetailsDefaults(IDictionary<int, ClientErrorData> clientErrorMapping)
        {
            if (clientErrorMapping.TryGetValue(problemDetails.Status.GetValueOrDefault(), out var clientErrorData))
            {
                problemDetails.Title ??= clientErrorData.Title;
                problemDetails.Type ??= clientErrorData.Link;
            }

            return problemDetails;
        }

        public TProblem AddProblemDetailsExtensions(string? traceIdentifier = null)
        {
            var traceId = Activity.Current?.Id ?? traceIdentifier;
            if (traceId != null)
            {
                problemDetails.Extensions["traceId"] = traceId;
            }

            return problemDetails;
        }

        public TProblem AddProblemDetailsExtensions(IReadOnlyCollection<Error> errors)
        {
            problemDetails.Extensions["errorCodes"] = errors.Select(static e => e.GetType().Name).ToArray();
            problemDetails.Extensions["errors"] = errors.ToArray();
            return problemDetails;
        }

        public TProblem AddProblemsAndStatuses(IEnumerable<ProblemDetails> problems)
        {
            problemDetails.Extensions["problems"] = problems.ToArray();
            return problemDetails;
        }
    }

    private static Dictionary<string, string[]> ToErrorDictionary(this ModelStateDictionary modelState) =>
        modelState
            .Select(static p => (p.Key, Messages: p.Value?.Errors.GetErrorMessages() ?? []))
            .Where(static x => x.Messages.Length > 0)
            .ToDictionary(static x => x.Key, static x => x.Messages);

    private static string[] GetErrorMessages(this ModelErrorCollection collection) =>
        collection switch
        {
            { Count: 1 } => [collection[0].GetErrorMessage()],
            not null => [.. collection.Select(static e => e.GetErrorMessage())],
            _ => [],
        };

    private static string GetErrorMessage(this ModelError error) =>
        string.IsNullOrEmpty(error.ErrorMessage)
            ? "The input was not valid."
            : error.ErrorMessage;
}
