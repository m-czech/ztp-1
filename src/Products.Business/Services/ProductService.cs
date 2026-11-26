using Products.Business.Dtos;
using Products.Business.Exceptions;
using Products.Business.Mapping;
using Products.Business.Validation;
using Products.DataAccess.Entities;
using Products.DataAccess.Repositories;

namespace Products.Business.Services;

public interface IProductService
{
    Task<IReadOnlyList<ProductSummaryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ProductDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductDetailsDto> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default);
    Task<ProductDetailsDto> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductHistoryEntryDto>> GetHistoryAsync(int id, CancellationToken cancellationToken = default);
}

internal sealed class ProductService(
    IProductRepository products,
    IProductHistoryRepository history,
    IProductValidator validator) : IProductService
{
    private const string ResourceName = "Product";

    public async Task<IReadOnlyList<ProductSummaryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var all = await products.GetAllAsync(cancellationToken);
        return all.Select(p => p.ToSummaryDto()).ToList();
    }

    public async Task<ProductDetailsDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await GetExistingAsync(id, cancellationToken);
        return product.ToDetailsDto();
    }

    public async Task<ProductDetailsDto> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAsync(request, productId: null, cancellationToken);

        var product = new Product();
        request.ApplyTo(product);
        await products.AddAsync(product, cancellationToken);

        return product.ToDetailsDto();
    }

    public async Task<ProductDetailsDto> UpdateAsync(int id, ProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await GetExistingAsync(id, cancellationToken);
        await validator.ValidateAsync(request, id, cancellationToken);

        request.ApplyTo(product);
        await products.UpdateAsync(product, cancellationToken);

        return product.ToDetailsDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await GetExistingAsync(id, cancellationToken);
        await products.RemoveAsync(product, cancellationToken);
    }

    public async Task<IReadOnlyList<ProductHistoryEntryDto>> GetHistoryAsync(int id, CancellationToken cancellationToken = default)
    {
        // History is kept after a product is deleted, so only an id that never existed is "not found".
        var entries = await history.GetByProductIdAsync(id, cancellationToken);
        if (entries.Count == 0)
        {
            throw new NotFoundException(ResourceName, id);
        }

        return entries.Select(e => e.ToDto()).ToList();
    }

    private async Task<Product> GetExistingAsync(int id, CancellationToken cancellationToken) =>
        await products.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(ResourceName, id);
}
