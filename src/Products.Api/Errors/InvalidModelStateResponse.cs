using Microsoft.AspNetCore.Mvc;

namespace Products.Api.Errors;

/// <summary>
/// Builds the 400 response for requests that cannot be bound (e.g. "quantity": 1.5 or malformed JSON).
/// JSON paths such as "$.quantity" are reported under the plain field name, consistent with business validation errors.
/// </summary>
public static class InvalidModelStateResponse
{
    private const string JsonPathPrefix = "$.";

    public static IActionResult Create(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value is { Errors.Count: > 0 })
            .ToDictionary(
                entry => ToFieldName(entry.Key),
                entry => entry.Key.StartsWith(JsonPathPrefix, StringComparison.Ordinal)
                    ? [$"The value of '{ToFieldName(entry.Key)}' is not valid for this field."]
                    : entry.Value!.Errors.Select(e => e.ErrorMessage).ToArray());

        return new BadRequestObjectResult(new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred."
        });
    }

    private static string ToFieldName(string key) =>
        key.StartsWith(JsonPathPrefix, StringComparison.Ordinal) ? key[JsonPathPrefix.Length..] : key;
}
