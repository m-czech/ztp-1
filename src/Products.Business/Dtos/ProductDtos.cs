namespace Products.Business.Dtos;

public sealed record ProductRequest(string? Name, string? Category, decimal? Price, int? Quantity);

public sealed record ProductSummaryDto(int Id, string Name, decimal Price);

public sealed record ProductDetailsDto(int Id, string Name, string Category, decimal Price, int Quantity);

public sealed record ProductHistoryEntryDto(
    long Id,
    int ProductId,
    string ChangeType,
    string? PropertyName,
    string? OldValue,
    string? NewValue,
    DateTimeOffset ChangedAt);
