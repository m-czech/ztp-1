namespace Products.DataAccess;

/// <summary>Raised when a write violates a unique constraint (e.g. two concurrent requests using the same product name).</summary>
public sealed class DuplicateValueException(Exception innerException)
    : Exception("A record with the same unique value already exists.", innerException);
