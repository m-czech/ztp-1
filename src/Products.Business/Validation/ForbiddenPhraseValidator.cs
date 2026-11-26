using Products.Business.Dtos;
using Products.DataAccess.Repositories;

namespace Products.Business.Validation;

public interface IForbiddenPhraseValidator
{
    /// <exception cref="Exceptions.ValidationException">Thrown when the phrase is invalid or already exists.</exception>
    Task ValidateAsync(ForbiddenPhraseRequest request, CancellationToken cancellationToken = default);
}

internal sealed class ForbiddenPhraseValidator(IForbiddenPhraseRepository phrases) : IForbiddenPhraseValidator
{
    public const int PhraseMaxLength = 50;
    private const string PhraseField = "phrase";

    public async Task ValidateAsync(ForbiddenPhraseRequest request, CancellationToken cancellationToken = default)
    {
        var errors = new ValidationErrors();
        var phrase = request.Phrase?.Trim();

        if (string.IsNullOrEmpty(phrase))
        {
            errors.Add(PhraseField, "Phrase is required.");
        }
        else if (phrase.Length > PhraseMaxLength)
        {
            errors.Add(PhraseField, $"Phrase cannot be longer than {PhraseMaxLength} characters.");
        }
        else if (await phrases.ExistsAsync(phrase, cancellationToken))
        {
            errors.Add(PhraseField, $"Phrase '{phrase}' is already on the list.");
        }

        errors.ThrowIfAny();
    }
}
