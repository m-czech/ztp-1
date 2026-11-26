using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Products.DataAccess.Entities;

namespace Products.DataAccess.History;

/// <summary>
/// Records every change made to <see cref="Product"/> entities as <see cref="ProductHistoryEntry"/> rows.
/// History entries are added to the same unit of work, so they are saved atomically with the product change.
/// </summary>
public sealed class ProductHistoryInterceptor(TimeProvider timeProvider) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        RecordHistory(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        RecordHistory(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void RecordHistory(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        var changedAt = timeProvider.GetUtcNow();
        var historyEntries = context.ChangeTracker.Entries<Product>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .SelectMany(e => CreateHistoryEntries(e, changedAt))
            .ToList();

        context.Set<ProductHistoryEntry>().AddRange(historyEntries);
    }

    private static IEnumerable<ProductHistoryEntry> CreateHistoryEntries(EntityEntry<Product> entry, DateTimeOffset changedAt)
    {
        var productId = entry.Entity.Id;

        return entry.State switch
        {
            EntityState.Added => TrackedProperties(entry)
                .Select(p => NewEntry(productId, ProductChangeType.Created, changedAt, p.Metadata.Name, null, p.CurrentValue)),

            EntityState.Modified => TrackedProperties(entry)
                .Where(p => p.IsModified && !Equals(p.OriginalValue, p.CurrentValue))
                .Select(p => NewEntry(productId, ProductChangeType.Updated, changedAt, p.Metadata.Name, p.OriginalValue, p.CurrentValue)),

            EntityState.Deleted => [NewEntry(productId, ProductChangeType.Deleted, changedAt, null, null, null)],

            _ => []
        };
    }

    private static IEnumerable<PropertyEntry> TrackedProperties(EntityEntry<Product> entry) =>
        entry.Properties.Where(p => !p.Metadata.IsPrimaryKey());

    private static ProductHistoryEntry NewEntry(
        int productId,
        ProductChangeType changeType,
        DateTimeOffset changedAt,
        string? propertyName,
        object? oldValue,
        object? newValue) => new()
    {
        ProductId = productId,
        ChangeType = changeType,
        ChangedAt = changedAt,
        PropertyName = propertyName,
        OldValue = Format(oldValue),
        NewValue = Format(newValue)
    };

    // Decimals use a fixed scale so values read back from numeric(18,2) and values set from requests look the same.
    private static string? Format(object? value) => value switch
    {
        null => null,
        decimal number => number.ToString("0.00", CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture)
    };
}
