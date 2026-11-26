using Products.Business.Dtos;
using Products.Business.Exceptions;
using Products.Business.Mapping;
using Products.Business.Validation;
using Products.DataAccess.Entities;
using Products.DataAccess.Repositories;

namespace Products.Business.Services;

public interface IForbiddenPhraseService
{
    Task<IReadOnlyList<ForbiddenPhraseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<ForbiddenPhraseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ForbiddenPhraseDto> AddAsync(ForbiddenPhraseRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

internal sealed class ForbiddenPhraseService(
    IForbiddenPhraseRepository phrases,
    IForbiddenPhraseValidator validator) : IForbiddenPhraseService
{
    private const string ResourceName = "Forbidden phrase";

    public async Task<IReadOnlyList<ForbiddenPhraseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var all = await phrases.GetAllAsync(cancellationToken);
        return all.Select(p => p.ToDto()).ToList();
    }

    public async Task<ForbiddenPhraseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var phrase = await GetExistingAsync(id, cancellationToken);
        return phrase.ToDto();
    }

    public async Task<ForbiddenPhraseDto> AddAsync(ForbiddenPhraseRequest request, CancellationToken cancellationToken = default)
    {
        await validator.ValidateAsync(request, cancellationToken);

        var phrase = new ForbiddenPhrase { Phrase = request.Phrase!.Trim() };
        await phrases.AddAsync(phrase, cancellationToken);

        return phrase.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var phrase = await GetExistingAsync(id, cancellationToken);
        await phrases.RemoveAsync(phrase, cancellationToken);
    }

    private async Task<ForbiddenPhrase> GetExistingAsync(int id, CancellationToken cancellationToken) =>
        await phrases.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException(ResourceName, id);
}
