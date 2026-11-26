namespace Products.Business.Exceptions;

public sealed class NotFoundException(string resource, int id)
    : Exception($"{resource} with id {id} was not found.");
