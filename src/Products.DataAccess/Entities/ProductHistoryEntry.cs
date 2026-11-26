namespace Products.DataAccess.Entities;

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
