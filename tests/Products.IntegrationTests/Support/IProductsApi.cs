using Refit;

namespace Products.IntegrationTests.Support;

public interface IProductsApi
{
    [Get("/api/v1/products")]
    Task<IApiResponse<List<ProductSummary>>> GetAllAsync();

    [Get("/api/v1/products/{id}")]
    Task<IApiResponse<ProductDetails>> GetByIdAsync(int id);

    [Post("/api/v1/products")]
    Task<IApiResponse<ProductDetails>> CreateAsync([Body] ProductRequest request);

    /// <summary>Sends the body unchanged, e.g. to post JSON that does not fit the contract.</summary>
    [Post("/api/v1/products")]
    Task<IApiResponse<ProductDetails>> CreateRawAsync([Body] HttpContent body);

    [Put("/api/v1/products/{id}")]
    Task<IApiResponse<ProductDetails>> UpdateAsync(int id, [Body] ProductRequest request);

    [Delete("/api/v1/products/{id}")]
    Task<IApiResponse> DeleteAsync(int id);

    [Get("/api/v1/products/{id}/history")]
    Task<IApiResponse<List<ProductHistoryEntry>>> GetHistoryAsync(int id);
}
