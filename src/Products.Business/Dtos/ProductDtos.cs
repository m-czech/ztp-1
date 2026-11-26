namespace Products.Business.Dtos;

/// <summary>Payload used both to create and to update a product.</summary>
public sealed record ProductRequest(string? Name, string? Category, decimal? Price, int? Quantity);

/// <summary>Most important product information, returned by the list endpoint.</summary>
public sealed record ProductSummaryDto(int Id, string Name, decimal Price);

/// <summary>Full product information.</summary>
public sealed record ProductDetailsDto(int Id, string Name, string Category, decimal Price, int Quantity);

public sealed record ProductHistoryEntryDto(
    long Id,
    int ProductId,
    string ChangeType,
    string? PropertyName,
    string? OldValue,
    string? NewValue,
    DateTimeOffset ChangedAt);
