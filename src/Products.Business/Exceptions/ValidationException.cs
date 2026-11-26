namespace Products.Business.Exceptions;

/// <summary>Raised when input violates business rules. Errors are grouped by the (camelCase) field name.</summary>
public sealed class ValidationException(IReadOnlyDictionary<string, string[]> errors)
    : Exception("One or more validation errors occurred.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
