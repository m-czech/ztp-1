namespace Products.DataAccess;

public sealed class DuplicateValueException(Exception innerException)
    : Exception("A record with the same unique value already exists.", innerException);
