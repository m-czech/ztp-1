using Products.DataAccess.Entities;

namespace Products.DataAccess.Repositories;

public interface IForbiddenPhraseRepository
{
    Task<IReadOnlyList<ForbiddenPhrase>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ForbiddenPhrase?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string phrase, CancellationToken cancellationToken = default);
    Task AddAsync(ForbiddenPhrase phrase, CancellationToken cancellationToken = default);
    Task RemoveAsync(ForbiddenPhrase phrase, CancellationToken cancellationToken = default);
}
