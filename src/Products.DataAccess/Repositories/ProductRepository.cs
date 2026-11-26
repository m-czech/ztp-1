using Microsoft.EntityFrameworkCore;
using Products.DataAccess.Entities;

namespace Products.DataAccess.Repositories;

internal sealed class ProductRepository(AppDbContext db) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, int? excludedProductId = null, CancellationToken cancellationToken = default)
    {
        var normalized = name.ToLower();
        return db.Products.AnyAsync(
            p => p.Name.ToLower() == normalized && (excludedProductId == null || p.Id != excludedProductId),
            cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken = default)
    {
        // AddAsync lets the HiLo generator fetch the next id block asynchronously.
        await db.Products.AddAsync(product, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task UpdateAsync(Product product, CancellationToken cancellationToken = default)
    {
        db.Products.Update(product);
        return db.SaveChangesAsync(cancellationToken);
    }

    public Task RemoveAsync(Product product, CancellationToken cancellationToken = default)
    {
        db.Products.Remove(product);
        return db.SaveChangesAsync(cancellationToken);
    }
}
