using Microsoft.EntityFrameworkCore;
using Products.DataAccess.Entities;

namespace Products.DataAccess.Repositories;

internal sealed class ForbiddenPhraseRepository(AppDbContext db) : IForbiddenPhraseRepository
{
    public async Task<IReadOnlyList<ForbiddenPhrase>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.ForbiddenPhrases.AsNoTracking().OrderBy(f => f.Id).ToListAsync(cancellationToken);

    public Task<ForbiddenPhrase?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.ForbiddenPhrases.FirstOrDefaultAsync(f => f.Id == id, cancellationToken);

    public Task<bool> ExistsAsync(string phrase, CancellationToken cancellationToken = default)
    {
        var normalized = phrase.ToLower();
        return db.ForbiddenPhrases.AnyAsync(f => f.Phrase.ToLower() == normalized, cancellationToken);
    }

    public Task AddAsync(ForbiddenPhrase phrase, CancellationToken cancellationToken = default)
    {
        db.ForbiddenPhrases.Add(phrase);
        return db.SaveChangesAsync(cancellationToken);
    }

    public Task RemoveAsync(ForbiddenPhrase phrase, CancellationToken cancellationToken = default)
    {
        db.ForbiddenPhrases.Remove(phrase);
        return db.SaveChangesAsync(cancellationToken);
    }
}
