using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace HomeInventory.Web.ErrorHandling;

internal static class ProblemDetailsExtensions
{
    extension(ValidationProblemDetails problemDetails)
    {
        public ValidationProblemDetails ApplyErrors(ModelStateDictionary modelStateDictionary)
        {
            problemDetails.Errors = modelStateDictionary.ToErrorDictionary();
            return problemDetails;
        }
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

    extension(ModelStateDictionary modelState)
    {
        private Dictionary<string, string[]> ToErrorDictionary() =>
            modelState
                .Select(static p => (p.Key, Messages: p.Value?.Errors.GetErrorMessages() ?? []))
                .Where(static x => x.Messages.Length > 0)
                .ToDictionary(static x => x.Key, static x => x.Messages);
    }

    extension(ModelErrorCollection collection)
    {
        private string[] GetErrorMessages() =>
            collection switch
            {
                { Count: 1 } => [collection[0].GetErrorMessage()],
                not null => [.. collection.Select(static e => e.GetErrorMessage())],
                _ => [],
            };
    }

    extension(ModelError error)
    {
        private string GetErrorMessage() =>
            string.IsNullOrEmpty(error.ErrorMessage)
                ? "The input was not valid."
                : error.ErrorMessage;
    }
}
