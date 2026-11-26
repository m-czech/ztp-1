using Refit;

namespace Products.IntegrationTests.Support;

public interface IForbiddenPhrasesApi
{
    [Get("/api/v1/forbidden-phrases")]
    Task<IApiResponse<List<ForbiddenPhrase>>> GetAllAsync();

    [Post("/api/v1/forbidden-phrases")]
    Task<IApiResponse<ForbiddenPhrase>> AddAsync([Body] ForbiddenPhraseRequest request);

    [Delete("/api/v1/forbidden-phrases/{id}")]
    Task<IApiResponse> DeleteAsync(int id);
}
