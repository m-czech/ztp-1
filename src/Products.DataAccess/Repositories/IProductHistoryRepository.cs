using Products.DataAccess.Entities;

namespace Products.DataAccess.Repositories;

public interface IProductHistoryRepository
{
    Task<IReadOnlyList<ProductHistoryEntry>> GetByProductIdAsync(int productId, CancellationToken cancellationToken = default);
}
