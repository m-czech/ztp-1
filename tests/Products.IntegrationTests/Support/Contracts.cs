namespace Products.IntegrationTests.Support;

// The tests keep their own copies of the HTTP contracts, so the API is tested as a black box.

public sealed record ProductRequest(string? Name, string? Category, decimal? Price, int? Quantity);

public sealed record ProductSummary(int Id, string Name, decimal Price);

public sealed record ProductDetails(int Id, string Name, string Category, decimal Price, int Quantity);

public sealed record ProductHistoryEntry(
    long Id,
    int ProductId,
    string ChangeType,
    string? PropertyName,
    string? OldValue,
    string? NewValue,
    DateTimeOffset ChangedAt);

public sealed record ForbiddenPhraseRequest(string? Phrase);

public sealed record ForbiddenPhrase(int Id, string Phrase);

public sealed record ProblemResponse(int? Status, string? Title, Dictionary<string, string[]>? Errors);
