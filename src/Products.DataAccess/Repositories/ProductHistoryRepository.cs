using Microsoft.EntityFrameworkCore;
using Products.DataAccess.Entities;

namespace Products.DataAccess.Repositories;

internal sealed class ProductHistoryRepository(AppDbContext db) : IProductHistoryRepository
{
    public async Task<IReadOnlyList<ProductHistoryEntry>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default) =>
        await db.ProductHistory.AsNoTracking()
            .Where(h => h.ProductId == productId)
            .OrderBy(h => h.ChangedAt)
            .ThenBy(h => h.PropertyName)
            .ThenBy(h => h.Id)
            .ToListAsync(cancellationToken);
}
