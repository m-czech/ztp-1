namespace Products.DataAccess.Entities;

/// <summary>
/// A single recorded change of a product. Intentionally has no foreign key to <see cref="Product"/>,
/// so the history survives deletion of the product.
/// </summary>
public class ProductHistoryEntry
{
    public long Id { get; set; }
    public int ProductId { get; set; }
    public ProductChangeType ChangeType { get; set; }
    public string? PropertyName { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTimeOffset ChangedAt { get; set; }
}
